using TS.Domain.ImageDomain;
using TS.Domain.PlaceDomain;
using TS.Domain.RequestDomain;
using TS.Domain.RequestDomain.Enums;
using TS.Domain.RequestDomain.ValueObjects;
using TS.Domain.UserDomain;

namespace TS.Tests.Shared;

public class RequestBuilder
{
    private CoordinateVO _startCoordinates = CoordinateVO.Create(52.0, 13.0);
    private CoordinateVO _endCoordinates = CoordinateVO.Create(53.0, 14.0);
    private Place? _startPlace;
    private Place? _endPlace;
    private ImageLink? _image;
    private DateTime _startDate = DateTime.UtcNow.AddDays(1);
    private int _freeSeats = 3;
    private User _leader = new UserBuilder().Build();
    private CarSeat[]? _occupiedSeatsByLeader;
    private bool _isDriverSearchFeatureEnabled;
    private bool _isSeatsFeatureEnabled;
    private int _price;

    public RequestBuilder WithFreeSeats(int freeSeats)
    {
        _freeSeats = freeSeats;
        return this;
    }

    public RequestBuilder WithStartDate(DateTime date)
    {
        _startDate = date;
        return this;
    }

    public RequestBuilder WithPlaces(Place? start, Place? end)
    {
        _startPlace = start;
        _endPlace = end;
        return this;
    }

    public RequestBuilder WithImage(ImageLink? image)
    {
        _image = image;
        return this;
    }
    
    public RequestBuilder WithLeader(User user)
    {
        _leader = user;
        return this;
    }
    
    public RequestBuilder WithDriverSearchFeature()
    {
        _isDriverSearchFeatureEnabled = true;
        return this;
    }
    
    public RequestBuilder WithOccupiedSeatsByLeader(CarSeat[] occupiedSeatsByLeader)
    {
        _occupiedSeatsByLeader = occupiedSeatsByLeader;
        return this;
    }
    
    public RequestBuilder WithSeatsFeatureOnlyAsDriver()
    {
        _isSeatsFeatureEnabled = true;
        return this;
    }
    
    public RequestBuilder WithPrice(int price)
    {
        _price = price;
        return this;
    }

    public Request BuildAsUser()
    {
        return Request.CreateAsUser(
            _leader,
            _startCoordinates,
            _endCoordinates,
            _startPlace,
            _endPlace,
            _startDate,
            _freeSeats,
            _occupiedSeatsByLeader,
            _isDriverSearchFeatureEnabled,
            _image);
    }
    
    public Request BuildAsDriver()
    {
        if (_leader.CarModel is null)
        {
            var carModel = new CarModel();
            _leader.ChangeCarModel(carModel);
        }
        
        return Request.CreateAsDriver(
            _leader,
            _startCoordinates,
            _endCoordinates,
            _startPlace,
            _endPlace,
            _startDate,
            _freeSeats,
            _isSeatsFeatureEnabled,
            _image,
            _occupiedSeatsByLeader,
            _price
        );
    }
}
