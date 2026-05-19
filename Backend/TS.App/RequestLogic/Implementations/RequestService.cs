using Microsoft.Extensions.Options;
using NetTopologySuite.Geometries;
using TS.App.Interfaces.Locks;
using TS.App.Interfaces.Notifications;
using TS.App.Interfaces.QueryServices;
using TS.App.Interfaces.Repositories;
using TS.App.Interfaces.Stores;
using TS.App.RequestLogic.DTOs;
using TS.App.RequestLogic.Events;
using TS.App.RequestLogic.Exceptions;
using TS.App.RequestLogic.Interfaces;
using TS.App.Shared.Exceptions;
using TS.App.Shared.Options;
using TS.Domain.ImageDomain;
using TS.Domain.PlaceDomain;
using TS.Domain.RequestDomain;
using TS.Domain.RequestDomain.Enums;
using TS.Domain.RequestDomain.ValueObjects;
using TS.Domain.Shared.Exceptions;

namespace TS.App.RequestLogic.Implementations;

public class RequestService(
    IRequestRepository requestRepository,
    IUserRepository userRepository,
    IPlaceRepository placeRepository,
    IRequestQueryService requestQueryService,
    ILockService lockService,
    IOptions<LockNamesOptions> lockNamesOptions,
    GeometryFactory geometryFactory,
    IImageStorageService imageStorageService,
    IImageRepository imageRepository,
    IEventPublisher eventPublisher
    ) : IRequestService
{
    private const int UserMaxActiveRequests = 3;

    public async Task JoinRequestAsync(Guid userId, Guid requestId, CarSeat? carSeat, CancellationToken ct)
    {
        await using var userRequestLock = await lockService.AcquireAsync(
            $"{lockNamesOptions.Value.UserRequestOperationLockName}:{userId}",
            TimeSpan.FromSeconds(10));
        
        await using var requestJoinLock = await lockService.AcquireAsync(
            $"{lockNamesOptions.Value.RequestJoinLockName}:{requestId}",
            TimeSpan.FromSeconds(10));
        
        if (!userRequestLock.IsAcquired)
        {
            throw new ConcurrentRequestException("The user performs other operations with requests");
        }

        if (!requestJoinLock.IsAcquired)
        {
            throw new ConcurrentRequestException("Somebody is joining request now");
        }
        
        var userActiveRequests = await requestRepository.GetUserActiveOrdersCountAsync(userId, ct);
        if (userActiveRequests >= UserMaxActiveRequests)
        {
            throw new TooManyRequestsException();
        }
        
        var request = await requestRepository.GetByIdAsync(requestId, ct);
        var user = await userRepository.GetByIdWithExternalProvidersAsync(userId, ct);
        var utcNow = DateTime.UtcNow;

        request.AddParticipant(user, utcNow, carSeat);

        await requestRepository.UpdateAsync(request, ct);

        var userJoinedRequestEvent = new UserJoinedEvent
        {
            Request = request,
            JoinedUser = user,
        };
        await eventPublisher.PublishAsync(userJoinedRequestEvent, ct);
    }

    public async Task CreateRequestAsync(CreateRequestData data, CancellationToken ct)
    {
        await using var userRequestLock = await lockService.AcquireAsync(
            $"{lockNamesOptions.Value.UserRequestOperationLockName}:{data.UserId}",
            TimeSpan.FromSeconds(10));
        if (!userRequestLock.IsAcquired)
        {
            throw new ConcurrentRequestException("The user performs other operations with requests");
        }
        
        var userActiveRequests = await requestRepository.GetUserActiveOrdersCountAsync(data.UserId, ct);
        if (userActiveRequests >= UserMaxActiveRequests)
        {
            throw new TooManyRequestsException();
        }

        CoordinateVO? startCoordinate = null;
        CoordinateVO? endCoordinate = null;
        Place? startPlace = null;
        Place? endPlace = null;
        if (data.StartCoordinates is not null && data.EndCoordinates is not null)
        {
            startCoordinate = CoordinateVO.Create(data.StartCoordinates.Latitude, data.StartCoordinates.Longitude);
            endCoordinate = CoordinateVO.Create(data.EndCoordinates.Latitude, data.EndCoordinates.Longitude);
            var startPoint = geometryFactory.CreatePoint(
                new Coordinate(data.StartCoordinates.Longitude, data.StartCoordinates.Latitude));
            var endPoint = geometryFactory.CreatePoint(
                new Coordinate(data.EndCoordinates.Longitude, data.EndCoordinates.Latitude));
            
            startPlace = await placeRepository.FindAreaFor(startPoint, ct);
            endPlace = await placeRepository.FindAreaFor(endPoint, ct);
        }
        else if (data.StartPlaceId is not null && data.EndPlaceId is not null)
        {
            startPlace = await placeRepository.GetByIdAsync(data.StartPlaceId.Value, ct);
            endPlace = await placeRepository.GetByIdAsync(data.EndPlaceId.Value, ct);
        }

        ImageLink? image = null;
        if (data.ImageId is Guid imageId)
        {
            image = await imageRepository.GetByIdAsync(imageId, ct);
        }

        Request request;
        var user = await userRepository.GetByIdWithExternalProvidersAsync(data.UserId, ct);
        if (data.RequestType == RequestType.ByUser)
        {
            request = Request.CreateAsUser(
                creator: user,
                startCoordinate: startCoordinate,
                endCoordinate: endCoordinate,
                startPlace: startPlace,
                endPlace: endPlace,
                startDate: data.StartDate,
                freeSeats: data.FreeSeats,
                occupiedSeatsByLeader: data.OccupiedSeats,
                image: image,
                isDriverSearchFeatureEnabled: data.IsDriverSearchFeatureEnabled);
        }
        else
        {
            request = Request.CreateAsDriver(
                leader: user,
                startCoordinate: startCoordinate,
                endCoordinate: endCoordinate,
                startPlace: startPlace,
                endPlace: endPlace,
                startDate: data.StartDate,
                freeSeats: data.FreeSeats,
                occupiedSeatsByLeader: data.OccupiedSeats,
                image: image,
                driverPrice: data.DriverPrice,
                isSeatsFeatureEnabled: data.IsSeatsFeatureEnabled);
        }
        
        await requestRepository.AddAsync(request, ct);
        
        var requestCreatedEvent = new RequestCreatedEvent
        {
            Request = request,
        };
        await eventPublisher.PublishAsync(requestCreatedEvent, ct);
    }

    public async Task DeleteParticipantAsync(DeleteParticipantData data, CancellationToken ct)
    {
        var requestLeaderId = await requestQueryService.GetLeaderIdAsync(data.RequestId, ct);
        if (data.CurrentUserId != data.ParticipantId && data.CurrentUserId != requestLeaderId)
            throw new NotEnoughRightsException();
        
        var removingParticipant = await userRepository.GetByIdWithExternalProvidersAsync(data.ParticipantId, ct);
        var request = await requestRepository.GetFullRequestByIdAsync(data.RequestId, ct);
        var leaderBeforeDeletingParticipant = request.LeaderId;
        
        request.DeleteParticipant(removingParticipant, DateTime.UtcNow);

        if (request.IsEmpty)
        {
            await requestRepository.RemoveAsync(request, ct);
            if (request.Image != null)
            {
                await imageStorageService.DeleteAsync(request.Image.StorageKey, ct);
            }
        }
        else
        {
            await requestRepository.UpdateAsync(request, ct);
        }

        var isLeaderChanged = request.LeaderId != leaderBeforeDeletingParticipant;
        if (!request.IsEmpty && !isLeaderChanged)
        {
            var participantRemovedEvent = new ParticipantRemovedEvent
            {
                RemovedUser = removingParticipant,
                CurrentUserId = data.CurrentUserId,
                Request = request,
            };
            await eventPublisher.PublishAsync(participantRemovedEvent, ct);
        }
        
        if (removingParticipant.Id == leaderBeforeDeletingParticipant && !request.IsEmpty)
        {
            var leaderChangedEvent = new LeaderChangedEvent
            {
                Request = request,
            };
            await eventPublisher.PublishAsync(leaderChangedEvent, ct);
        }
    }

    public async Task<RequestMainListItemWithParticipantsId[]> GetForMainListWithParticipantsId(
        MainListFilter mainListFilter,
        CancellationToken ct) => await requestQueryService.GetForMainListWithParticipantsId(mainListFilter, ct);

    public async Task<RequestCardWithParticipants> GetRequestCardWithParticipants(
        Guid userId,
        Guid requestId,
        CancellationToken ct)
    {
        var isParticipant = await requestQueryService.IsUserInRequestAsync(userId, requestId, ct);
        
        if (!isParticipant)
        {
            throw new NotEnoughRightsException();
        }
        
        var request = await requestQueryService.GetRequestCardWithParticipantsAsync(requestId, userId, ct);
        return request;
    }
    
    public async Task<RequestCard> GetRequestCard(Guid requestId, Guid? currentUserId, CancellationToken ct)
    {
        var request = await requestQueryService.GetRequestCardAsync(requestId, currentUserId, ct);
        return request;
    }

    public async Task<bool> IsUserInRequestAsync(Guid userId, Guid requestId, CancellationToken ct) =>
     await requestQueryService.IsUserInRequestAsync(userId, requestId, ct);
    
    public async Task<GetRequestsPaginationResult> GetUserMainListRequests(
        Guid userId,
        MyRequestsFilter myRequestsFilter,
        CancellationToken ct) =>
        await requestQueryService.GetUserMainListRequests(userId, myRequestsFilter, ct);
    
    public async Task RateParticipantAsync(
        RateParticipantData rateParticipantData,
        CancellationToken ct)
    {
        var isSelfRate = rateParticipantData.CurrentUserid == rateParticipantData.ParticipantId;
        if (isSelfRate)
        {
            throw new NotEnoughRightsException();
        }
        
        var request = await requestRepository.GetFullRequestByIdAsync(rateParticipantData.RequestId, ct);

        var isParticipant = request.Participants
            .Select(p => p.UserId)
            .Contains(rateParticipantData.CurrentUserid);
        var isLeader = request.LeaderId == rateParticipantData.CurrentUserid;
        var isDriver = request.RequestDriverCandidates.Where(rdc => rdc.IsChosen)
            .Select(rdc => rdc.DriverId).FirstOrDefault() == rateParticipantData.CurrentUserid;
        var isUserInRequest = isParticipant || isLeader || isDriver;
        
        if (!isUserInRequest)
        {
            throw new NotEnoughRightsException();
        }
        
        var isConsistent = rateParticipantData.Rate > 3;
        
        var utcNow = DateTime.UtcNow;
        var rating = RatingVO.Create(rateParticipantData.Rate, rateParticipantData.Comment);
        var createdRate = request.RateParticipant(
            rating: rating,
            rateParticipantData.ParticipantId,
            rateParticipantData.CurrentUserid,
            isConsistent,
            utcNow);

        if (!isConsistent && createdRate is not null)
        {
            var commentToCheckConsistencyCreatedEvent = new RateToCheckConsistencyCreatedEvent
            {
                RateId = createdRate.Id,
                RequestId = rateParticipantData.RequestId,
                Version = createdRate.Version,
                Rate = rateParticipantData.Rate,
                Text = rateParticipantData.Comment,
            };
            
            await eventPublisher.PublishAsync(commentToCheckConsistencyCreatedEvent, ct);
        }
        
        await requestRepository.UpdateAsync(request, ct);
    }

    public async Task JoinAsCandidateAsync(CandidateJoinDto candidateJoinDto, CancellationToken ct)
    {
        var request = await requestRepository.GetByIdWithCandidatesAsync(candidateJoinDto.RequestId, ct);
        var user = await userRepository.GetByIdAsync(candidateJoinDto.UserId, ct);
        
        var isCandidateAlreadyInRequest = request.RequestDriverCandidates.Any(rdc => rdc.DriverId == candidateJoinDto.UserId);

        var now = DateTime.UtcNow;
        request.AddCandidate(user, candidateJoinDto.Price, now);
        await userRepository.SaveChangesAsync(ct);

        if (!isCandidateAlreadyInRequest)
        {
            var candidateJoinedEvent = new CandidateJoinedEvent
            {
                Request = request,
            };
            await eventPublisher.PublishAsync(candidateJoinedEvent, ct);
        }
    }

    public async Task ChoseCandidateAsDriver(ChooseCandidateDto chooseCandidateDto, CancellationToken ct)
    {
        var request = await requestRepository.GetByIdWithCandidatesAsync(chooseCandidateDto.RequestId, ct);

        if (request.LeaderId != chooseCandidateDto.CurrentUserId)
        {
            throw new NotEnoughRightsException();
        }
        
        var user = await userRepository.GetByIdAsync(chooseCandidateDto.CandidateId, ct);
        var utcNow = DateTime.UtcNow;
        request.ChoseCandidate(user, utcNow);

        await requestRepository.SaveChangesAsync(ct);

        var candidateChosenEvent = new CandidateChosenEvent
        {
            Request = request
        };
        await eventPublisher.PublishAsync(candidateChosenEvent, ct);
    }

    public async Task DeleteCandidate(DeleteCandidateDto deleteCandidate, CancellationToken ct)
    {
        var request = await requestRepository.GetByIdWithCandidatesAsync(deleteCandidate.RequestId, ct);

        if (deleteCandidate.CurrentUserId != deleteCandidate.DeletingCandidateId &&
            request.LeaderId != deleteCandidate.CurrentUserId)
        {
            throw new NotEnoughRightsException();
        }

        var chosenCandidateBeforeDeleting = request.RequestDriverCandidates
            .FirstOrDefault(rdc => rdc.IsChosen);
        
        var deletingUser = await userRepository.GetByIdAsync(deleteCandidate.DeletingCandidateId, ct);
        request.DeleteCandidate(deletingUser, DateTime.UtcNow);
        await requestRepository.SaveChangesAsync(ct);

        if (chosenCandidateBeforeDeleting?.DriverId == deletingUser.Id &&
            deleteCandidate.CurrentUserId != request.LeaderId)
        {
            var driverLeftEvent = new DriverLeftEvent
            {
                Request = request
            };
            await eventPublisher.PublishAsync(driverLeftEvent, ct);
        }
    }
    
    public async Task<bool> IsInCandidatesAsync(Guid requestId, Guid userId, CancellationToken ct)
        => await requestQueryService.IsUserInCandidatesAsync(requestId, userId, ct);
}