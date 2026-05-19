using TS.Domain.ImageDomain;
using TS.Domain.PlaceDomain;
using TS.Domain.RequestDomain.Enums;
using TS.Domain.RequestDomain.Exceptions;
using TS.Domain.RequestDomain.ValueObjects;
using TS.Domain.Shared.Abstractions;
using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain;

namespace TS.Domain.RequestDomain;

public class Request : Entity
{
    private const int MaxFreeSeatsForDriver = 4;
    private const int MaxFreeSeatsForUser = 3;
    private const int SeatsInCar = 4;
    
    private readonly List<RequestParticipant> _participants = [];
    private readonly List<ParticipantToParticipantRequestRate> _participantRequestRates = [];
    private readonly List<RequestDriverCandidate> _requestDriverCandidates = [];
    
    public Guid LeaderId { get; private set; }
    public User Leader { get; private set; }
    
    public CoordinateVO? StartCoordinate { get; private set; }
    public CoordinateVO? EndCoordinate { get; private set; }
    
    public Guid? StartPlaceId { get; private set; }
    public Place? StartPlace { get; private set; }
    
    public Guid? EndPlaceId { get; private set; }
    public Place? EndPlace { get; private set; }
    
    public Guid? ImageId { get; private set; }
    public ImageLink? Image { get; private set; }

    public DateTime StartDate { get; private set; }
    
    public int FreeSeats { get; private set; }
    
    public CarSeat[]? OccupiedSeatsByLeader { get; private set; }
    
    public bool IsEmpty => _participants.Count == 0 && LeaderId == Guid.Empty;
    
    public IReadOnlyList<RequestParticipant> Participants => _participants;
    
    public IReadOnlyList<ParticipantToParticipantRequestRate> ParticipantRequestRates => _participantRequestRates;
    public IReadOnlyList<RequestDriverCandidate> RequestDriverCandidates => _requestDriverCandidates;

    public RequestType RequestType { get; private set; }
    
    public double? DriverPrice { get; private set; }
    
    public bool IsSeatsFeatureEnabled { get; private set; }
    
    public bool IsDriverSearchFeatureEnabled { get; private set; }
    
    private Request(
        User leader,
        CoordinateVO? startCoordinate,
        CoordinateVO? endCoordinate,
        Place? startPlace,
        Place? endPlace,
        DateTime startDate,
        int freeSeats,
        ImageLink? image,
        CarSeat[]? occupiedSeatsByLeader,
        RequestType requestType,
        double? driverPrice,
        bool isDriverSearchFeatureEnabled,
        bool isSeatsFeatureEnabled,
        Guid? id = null) : base(id ?? Guid.NewGuid())
    {
        Leader = leader;
        LeaderId = leader.Id;
        StartDate = startDate;
        FreeSeats = freeSeats;
        StartCoordinate = startCoordinate;
        EndCoordinate = endCoordinate;
        StartPlaceId = startPlace?.Id;
        EndPlaceId = endPlace?.Id;
        StartPlace = startPlace;
        EndPlace = endPlace;
        ImageId = image?.Id;
        OccupiedSeatsByLeader = occupiedSeatsByLeader;
        Image = image;
        RequestType = requestType;
        DriverPrice = driverPrice;
        IsSeatsFeatureEnabled = isSeatsFeatureEnabled;
        IsDriverSearchFeatureEnabled = isDriverSearchFeatureEnabled;
    }

    public static Request CreateAsDriver(
        User leader,
        CoordinateVO? startCoordinate,
        CoordinateVO? endCoordinate,
        Place? startPlace,
        Place? endPlace,
        DateTime startDate,
        int freeSeats,
        bool isSeatsFeatureEnabled,
        ImageLink? image,
        CarSeat[]? occupiedSeatsByLeader,
        double? driverPrice)
    {
        if (leader.CarModelId == null ||
            string.IsNullOrWhiteSpace(leader.FullName.Name) ||
            string.IsNullOrWhiteSpace(leader.FullName.Surname))
        {
            throw new DriverProfileEmptyException();
        }
        
        if(driverPrice < 0)
            throw new TooSmallException(nameof(driverPrice));
        
        if (freeSeats > MaxFreeSeatsForDriver)
            throw new TooLargeException(nameof(FreeSeats));
        
        if (freeSeats <= 0)
            throw new TooSmallException(nameof(FreeSeats));
        
        if (isSeatsFeatureEnabled)
        {
            if (SeatsInCar - freeSeats != (occupiedSeatsByLeader?.Length ?? 0))
            {
                throw new WrongOccupiedSeatsCountException();
            }
        }
        
        if (Equals(startPlace, endPlace) && startPlace != null && endPlace != null)
            throw new SameStartEndPlaceException();
        
        var now = DateTime.UtcNow;
        
        if (startDate <= now)
            throw new TooYearlyException();
        
        if(startDate > now.AddMonths(1))
            throw new TooLateException();
        
        return new Request(
            leader: leader,
            startCoordinate: startCoordinate,
            endCoordinate: endCoordinate,
            startPlace: startPlace,
            endPlace: endPlace,
            startDate:startDate,
            freeSeats:freeSeats,
            image: image,
            driverPrice: driverPrice,
            requestType:RequestType.ByDriver,
            occupiedSeatsByLeader: occupiedSeatsByLeader,
            isDriverSearchFeatureEnabled: false,
            isSeatsFeatureEnabled: isSeatsFeatureEnabled);
    }

    public static Request CreateAsUser(
        User creator,
        CoordinateVO? startCoordinate,
        CoordinateVO? endCoordinate,
        Place? startPlace,
        Place? endPlace,
        DateTime startDate,
        int freeSeats,
        CarSeat[]? occupiedSeatsByLeader,
        bool isDriverSearchFeatureEnabled,
        ImageLink? image = null)
    {
        var now = DateTime.UtcNow;

        var hasFullCoordinates = startCoordinate != null && endCoordinate != null;
        var hasFullPlaces = startPlace != null && endPlace != null;

        if (!hasFullCoordinates && !hasFullPlaces)
        {
            throw new IncompleteRouteDataException();
        }

        var isSeatsFeatureEnabled = occupiedSeatsByLeader != null;
        if (isSeatsFeatureEnabled)
        {
            if (SeatsInCar - freeSeats != occupiedSeatsByLeader.Length)
            {   
                throw new WrongOccupiedSeatsCountException();
            }
        }
        
        if (Equals(startPlace, endPlace) && startPlace != null && endPlace != null)
            throw new SameStartEndPlaceException();

        if (startDate <= now)
            throw new TooYearlyException();
        
        if(startDate > now.AddMonths(1))
            throw new TooLateException();

        if (freeSeats > MaxFreeSeatsForUser)
            throw new TooLargeException(nameof(FreeSeats));
        
        if (freeSeats <= 0)
            throw new TooSmallException(nameof(FreeSeats));

        return new Request(
            leader: creator,
            startCoordinate: startCoordinate,
            endCoordinate: endCoordinate,
            startPlace: startPlace,
            endPlace: endPlace,
            startDate:startDate,
            freeSeats:freeSeats,
            image: image,
            requestType:RequestType.ByUser,
            driverPrice: null,
            occupiedSeatsByLeader: occupiedSeatsByLeader,
            isDriverSearchFeatureEnabled: isDriverSearchFeatureEnabled,
            isSeatsFeatureEnabled: isSeatsFeatureEnabled);
    }

    public void AddParticipant(User user, DateTime utcNow, CarSeat? carSeat = null)
    {
        if(StartDate <= utcNow)
            throw new TooLateException();
        
        if (_participants.Count >= FreeSeats)
            throw new NotEnoughSeatsException();

        if (IsSeatsFeatureEnabled)
        {
            if (carSeat is null)
                throw new RequiredFieldException(nameof(CarSeat));

            if (_participants.Select(p => p.CarSeat).Contains(carSeat) ||
                (OccupiedSeatsByLeader != null && OccupiedSeatsByLeader.Contains(carSeat.Value)))
                throw new OccupiedSeatException();
        }
        
        var isParticipantInCandidates = _requestDriverCandidates.Any(p => p.DriverId == user.Id);
        if (isParticipantInCandidates)
        {
            throw new JoinedInOtherRoleException();
        }
        
        if(user.Id == LeaderId)
            throw new AlreadyJoinedException();

        if (_participants.Any(p => p.UserId == user.Id))
            throw new AlreadyJoinedException();
        
        var requestParticipant = RequestParticipant.Create(this, user, carSeat);
        _participants.Add(requestParticipant);
    }

    public void DeleteParticipant(User user, DateTime now)
    {
        if(StartDate <= now)
            throw new TooLateToLeave();
        
        _participants.RemoveAll(p => p.UserId == user.Id);

        if (LeaderId == user.Id)
        {
            var newLeader = _participants.FirstOrDefault();
            LeaderId = newLeader?.UserId ?? Guid.Empty;
            if (newLeader != null)
            {
                var newOccupiedSeats = newLeader.CarSeat;
                OccupiedSeatsByLeader = newOccupiedSeats != null ? [newOccupiedSeats.Value] : null;
                _participants.Remove(newLeader);
            }
            
            if (RequestType == RequestType.ByDriver)
            {
                RequestType = RequestType.ByUser;
                FreeSeats -= 1;
            }
        }
    }
    
    public CreatedRateInfo RateParticipant(
        RatingVO rating,
        Guid ratedUserId,
        Guid raterId,
        bool isConsistent,
        DateTime utcNow)
    {
        if (StartDate > utcNow)
        {
            throw new TooYearlyException();
        }

        var isRatedUserDriver = false;
        
        var ratedUser = _participants
            .Where(p => p.UserId == ratedUserId)
            .Select(p => p.User)
            .FirstOrDefault();
        if (ratedUser == null && LeaderId == ratedUserId)
        {
            ratedUser = Leader;
            if (RequestType == RequestType.ByDriver)
            {
                isRatedUserDriver = true;
            }
        }
        else if (ratedUser == null)
        {
            ratedUser = _requestDriverCandidates
                .Where(rdc => rdc.DriverId == ratedUserId && rdc.IsChosen)
                .Select(rdc => rdc.Driver)
                .FirstOrDefault();

            if (ratedUser != null)
            {
                isRatedUserDriver = true;
            }
        }
        
        if (ratedUser is null)
        { 
            throw new NotFoundException(nameof(ratedUser));
        }
        
        var existingRate = _participantRequestRates
            .FirstOrDefault(r => r.RatedParticipantId == ratedUserId && r.RaterId == raterId);
        
        if (isRatedUserDriver)
        {
            ratedUser.RateAsDriver(rating, isConsistent, existingRate);
        }
        else
        {
            ratedUser.RateAsPassenger(rating, isConsistent, existingRate);
        }
        
        if (existingRate != null)
        {
            existingRate.ChangeRate(rating, isConsistent);
            return new CreatedRateInfo
            {
                Version = existingRate.Version,
                Id = existingRate.Id,
            };
        }

        var newRate = ParticipantToParticipantRequestRate.Create(rating, ratedUserId, raterId, Id, isConsistent);
        _participantRequestRates.Add(newRate);
        return new CreatedRateInfo
        {
            Version = newRate.Version,
            Id = newRate.Id,
        };
    }

    public void AddCandidate(User driver, int price, DateTime utcNow)
    {
        if (!IsDriverSearchFeatureEnabled)
        {
            throw new WrongRequestTypeException();
        }
        
        if(StartDate <= utcNow)
            throw new TooLateException();
        
        if (driver.CarModelId == null ||
            string.IsNullOrWhiteSpace(driver.FullName.Name) ||
            string.IsNullOrWhiteSpace(driver.FullName.Surname))
        {
            throw new DriverProfileEmptyException();
        }
        
        var isCandidateAlreadyChosen = _requestDriverCandidates.Any(c => c.IsChosen);
        if (isCandidateAlreadyChosen)
        {
            throw new AlreadyChosenException();
        }
        
        var isCandidateInParticipants = _participants.Any(p => p.UserId == driver.Id);
        if (isCandidateInParticipants)
        {
            throw new JoinedInOtherRoleException();
        }
        
        var existingCandidate = _requestDriverCandidates.FirstOrDefault(c => c.DriverId == driver.Id);
        if (existingCandidate is not null)
        {
            existingCandidate.ChangePrice(price);
            return;
        }
        
        var candidate = RequestDriverCandidate.Create(this, driver, price);
        _requestDriverCandidates.Add(candidate);
    }

    public void ChoseCandidate(User candidate, DateTime utcNow)
    {
        if(StartDate <= utcNow)
            throw new TooLateException();
        
        if (!IsDriverSearchFeatureEnabled)
            throw new WrongRequestTypeException();

        var selectedCandidate = _requestDriverCandidates
            .FirstOrDefault(c => c.DriverId == candidate.Id);

        if (selectedCandidate is null)
            throw new NotFoundException(nameof(candidate));

        selectedCandidate.Chose();

        _requestDriverCandidates.RemoveAll(c => c.DriverId != candidate.Id);
    }
    
    public void DeleteCandidate(User candidate, DateTime now)
    {
        if (!IsDriverSearchFeatureEnabled)
            throw new WrongRequestTypeException();

        if (StartDate <= now)
            throw new TooLateToLeave();
        
        var candidateToRemove = _requestDriverCandidates.
            FirstOrDefault(c => c.DriverId == candidate.Id);
        
        if(candidateToRemove is null)
            throw new NotFoundException(nameof(candidate));

        _requestDriverCandidates.Remove(candidateToRemove);
    }
    
    // EF
    private Request() {}
}