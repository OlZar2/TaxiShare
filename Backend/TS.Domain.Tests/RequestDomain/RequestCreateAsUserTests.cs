using TS.Domain.PlaceDomain;
using TS.Domain.RequestDomain;
using TS.Domain.RequestDomain.Enums;
using TS.Domain.RequestDomain.Exceptions;
using TS.Domain.RequestDomain.ValueObjects;
using TS.Domain.Shared.Exceptions;
using TS.Tests.Shared;

namespace TS.Tests.RequestDomain;

public class RequestCreateAsUserTests
{
    public static IEnumerable<object?[]> InvalidLocationDataCases()
    {
        var startCoordinate = CoordinateVO.Create(52.0, 13.0);
        var endCoordinate = CoordinateVO.Create(53.0, 14.0);

        var startPlace = PlaceFactory.Create("Start", Guid.NewGuid());
        var endPlace = PlaceFactory.Create("End", Guid.NewGuid());
        
        yield return [null, null, null, null];

        yield return [startCoordinate, null, null, null];
        yield return [null, endCoordinate, null, null];

        yield return [null, null, startPlace, null];
        yield return [null, null, null, endPlace];

        yield return [startCoordinate, null, startPlace, null];
        yield return [null, endCoordinate, null, endPlace];

        yield return [startCoordinate, null, null, endPlace];
        yield return [null, endCoordinate, startPlace, null];
    }
    
    [Fact]
    public void ShouldThrowSameStartEndPlaceException_WhenStartPlaceEqualsEndPlace()
    {
        // Arrange
        var leader = new UserBuilder().Build();
        var startCoordinate = CoordinateVO.Create(52.0, 13.0);
        var endCoordinate = CoordinateVO.Create(53.0, 14.0);
        var startDate = DateTime.UtcNow.AddDays(1);
        var freeSeats = 1;
        
        var placeId = Guid.NewGuid();
        var samePlace = PlaceFactory.Create("Test", placeId);

        // Act
        Action act = () => Request.CreateAsUser(
            leader,
            startCoordinate,
            endCoordinate,
            startPlace: samePlace,
            endPlace: samePlace,
            startDate: startDate,
            freeSeats: freeSeats,
            occupiedSeatsByLeader: null,
            isDriverSearchFeatureEnabled: false,
            image: null);

        // Assert
        Assert.Throws<SameStartEndPlaceException>(act);
    }
    
    [Fact]
    public void ShouldThrowTooYearlyException_WhenStartDateIsInPast()
    {
        // Arrange
        var leader = new UserBuilder().Build();
        var startCoordinate = CoordinateVO.Create(52.0, 13.0);
        var endCoordinate = CoordinateVO.Create(53.0, 14.0);
        var startDate = DateTime.UtcNow.AddMinutes(-1);
        var freeSeats = 1;

        // Act
        Action act = () => Request.CreateAsUser(
            leader,
            startCoordinate,
            endCoordinate,
            startPlace: null,
            endPlace: null,
            startDate: startDate,
            freeSeats: freeSeats,
            occupiedSeatsByLeader: null,
            isDriverSearchFeatureEnabled: false,
            image: null);

        // Assert
        Assert.Throws<TooYearlyException>(act);
    }
    
    [Fact]
    public void ShouldThrowTooLateException_WhenStartDateIsMoreThanOneMonthAway()
    {
        // Arrange
        var leader = new UserBuilder().Build();
        var startCoordinate = CoordinateVO.Create(52.0, 13.0);
        var endCoordinate = CoordinateVO.Create(53.0, 14.0);
        var startDate = DateTime.UtcNow.AddMonths(2);
        var freeSeats = 1;

        // Act
        Action act = () => Request.CreateAsUser(
            leader,
            startCoordinate,
            endCoordinate,
            startPlace: null,
            endPlace: null,
            startDate: startDate,
            freeSeats: freeSeats,
            occupiedSeatsByLeader: null,
            isDriverSearchFeatureEnabled: false,
            image: null);

        // Assert
        Assert.Throws<TooLateException>(act);
    }
    
    [Fact]
    public void ShouldThrowTooLargeException_WhenFreeSeatsGreaterThanMax()
    {
        // Arrange
        var leader = new UserBuilder().Build();
        var startCoordinate = CoordinateVO.Create(52.0, 13.0);
        var endCoordinate = CoordinateVO.Create(53.0, 14.0);
        var startDate = DateTime.UtcNow.AddDays(1);
        var freeSeats = 4;

        // Act
        Action act = () => Request.CreateAsUser(
            leader,
            startCoordinate,
            endCoordinate,
            startPlace: null,
            endPlace: null,
            startDate: startDate,
            freeSeats: freeSeats,
            occupiedSeatsByLeader: null,
            isDriverSearchFeatureEnabled: false,
            image: null);

        // Assert
        Assert.Throws<TooLargeException>(act);
    }
    
    [Fact]
    public void ShouldThrowTooSmallException_WhenFreeSeatsIsZero()
    {
        // Arrange
        var leader = new UserBuilder().Build();
        var startCoordinate = CoordinateVO.Create(52.0, 13.0);
        var endCoordinate = CoordinateVO.Create(53.0, 14.0);
        var startDate = DateTime.UtcNow.AddDays(1);
        var freeSeats = 0;

        // Act
        Action act = () => Request.CreateAsUser(
            leader,
            startCoordinate,
            endCoordinate,
            startPlace: null,
            endPlace: null,
            startDate: startDate,
            freeSeats: freeSeats,
            occupiedSeatsByLeader: null,
            isDriverSearchFeatureEnabled: false,
            image: null);

        // Assert
        Assert.Throws<TooSmallException>(act);
    }
    
    [Theory]
    [MemberData(nameof(InvalidLocationDataCases))]
    public void ShouldThrowNotEnoughCoordinatesDataToCreateRequestException_WhenLocationDataIsIncomplete(
        CoordinateVO? startCoordinate,
        CoordinateVO? endCoordinate,
        Place? startPlace,
        Place? endPlace)
    {
        // Arrange
        var leader = new UserBuilder().Build();
        var startDate = DateTime.UtcNow.AddDays(1);
        var freeSeats = 2;
        CarSeat[] occupiedSeatsByLeader = [CarSeat.RearLeft, CarSeat.RearRight];

        // Act
        Action act = () => Request.CreateAsUser(
            leader,
            startCoordinate,
            endCoordinate,
            startPlace,
            endPlace,
            startDate,
            freeSeats,
            occupiedSeatsByLeader,
            isDriverSearchFeatureEnabled: false,
            image: null);

        // Assert
        Assert.Throws<IncompleteRouteDataException>(act);
    }
    
    [Fact]
    public void ShouldCreateRequest_WhenOnlyCoordinatesAreProvided()
    {
        // Arrange
        var leader = new UserBuilder().Build();
        var startCoordinate = CoordinateVO.Create(52.0, 13.0);
        var endCoordinate = CoordinateVO.Create(53.0, 14.0);
        var startDate = DateTime.UtcNow.AddDays(1);
        var freeSeats = 2;
        CarSeat[] occupiedSeatsByLeader = [CarSeat.RearLeft, CarSeat.RearRight];

        // Act
        var request = Request.CreateAsUser(
            leader,
            startCoordinate,
            endCoordinate,
            startPlace: null,
            endPlace: null,
            startDate,
            freeSeats,
            occupiedSeatsByLeader,
            isDriverSearchFeatureEnabled: false,
            image: null);

        // Assert
        Assert.Equal(startCoordinate, request.StartCoordinate);
        Assert.Equal(endCoordinate, request.EndCoordinate);
        Assert.Null(request.StartPlace);
        Assert.Null(request.EndPlace);
    }
    
    [Fact]
    public void ShouldCreateRequest_WhenOnlyPlacesAreProvided()
    {
        // Arrange
        var leader = new UserBuilder().Build();
        var startPlace = PlaceFactory.Create("Start", Guid.NewGuid());
        var endPlace = PlaceFactory.Create("End", Guid.NewGuid());
        var startDate = DateTime.UtcNow.AddDays(1);
        var freeSeats = 2;
        CarSeat[] occupiedSeatsByLeader = [CarSeat.RearLeft, CarSeat.RearRight];

        // Act
        var request = Request.CreateAsUser(
            leader,
            startCoordinate: null,
            endCoordinate: null,
            startPlace,
            endPlace,
            startDate,
            freeSeats,
            occupiedSeatsByLeader,
            isDriverSearchFeatureEnabled: false,
            image: null);

        // Assert
        Assert.Equal(startPlace, request.StartPlace);
        Assert.Equal(endPlace, request.EndPlace);
        Assert.Null(request.StartCoordinate);
        Assert.Null(request.EndCoordinate);
    }
    
    [Fact]
    public void ShouldThrowWrongOccupiedSeatsCountException_WhenOccupiedSeatsCountDoesNotMatchFreeSeats()
    {
        // Arrange
        var leader = new UserBuilder().Build();
        var startCoordinate = CoordinateVO.Create(52.0, 13.0);
        var endCoordinate = CoordinateVO.Create(53.0, 14.0);
        var startDate = DateTime.UtcNow.AddDays(1);
        var freeSeats = 2;

        CarSeat[] occupiedSeatsByLeader = [CarSeat.RearLeft];

        // Act
        Action act = () => Request.CreateAsUser(
            leader,
            startCoordinate,
            endCoordinate,
            startPlace: null,
            endPlace: null,
            startDate: startDate,
            freeSeats: freeSeats,
            occupiedSeatsByLeader: occupiedSeatsByLeader,
            isDriverSearchFeatureEnabled: false,
            image: null);

        // Assert
        Assert.Throws<WrongOccupiedSeatsCountException>(act);
    }
    
    [Fact]
    public void ShouldCreateRequestWithDisabledSeatsFeature_WhenOccupiedSeatsByLeaderIsNull()
    {
        // Arrange
        var leader = new UserBuilder().Build();
        var startCoordinate = CoordinateVO.Create(52.0, 13.0);
        var endCoordinate = CoordinateVO.Create(53.0, 14.0);
        var startDate = DateTime.UtcNow.AddDays(1);
        var freeSeats = 2;

        // Act
        var request = Request.CreateAsUser(
            leader,
            startCoordinate,
            endCoordinate,
            startPlace: null,
            endPlace: null,
            startDate: startDate,
            freeSeats: freeSeats,
            occupiedSeatsByLeader: null,
            isDriverSearchFeatureEnabled: false,
            image: null);

        // Assert
        Assert.False(request.IsSeatsFeatureEnabled);
    }
    
    [Fact]
    public void ShouldCreateRequestWithEnabledSeatsFeature_WhenOccupiedSeatsByLeaderIsProvided()
    {
        // Arrange
        var leader = new UserBuilder().Build();
        var startCoordinate = CoordinateVO.Create(52.0, 13.0);
        var endCoordinate = CoordinateVO.Create(53.0, 14.0);
        var startDate = DateTime.UtcNow.AddDays(1);
        var freeSeats = 2;

        CarSeat[] occupiedSeatsByLeader = [CarSeat.RearLeft, CarSeat.RearRight];

        // Act
        var request = Request.CreateAsUser(
            leader,
            startCoordinate,
            endCoordinate,
            startPlace: null,
            endPlace: null,
            startDate: startDate,
            freeSeats: freeSeats,
            occupiedSeatsByLeader: occupiedSeatsByLeader,
            isDriverSearchFeatureEnabled: false,
            image: null);

        // Assert
        Assert.True(request.IsSeatsFeatureEnabled);
    }
}