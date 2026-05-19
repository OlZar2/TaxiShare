using TS.Domain.RequestDomain;
using TS.Domain.RequestDomain.Enums;
using TS.Domain.RequestDomain.Exceptions;
using TS.Domain.RequestDomain.ValueObjects;
using TS.Domain.Shared.Exceptions;
using TS.Tests.Shared;

namespace TS.Tests.RequestDomain;

public class RequestCreateAsDriverTests
{
    [Fact]
    public void ShouldThrowDriverProfileEmptyException_WhenLeaderHasNoCarModel()
    {
        // Arrange
        var leader = new UserBuilder().Build();

        // Act
        Action act = () => Request.CreateAsDriver(
            leader: leader,
            startCoordinate: CoordinateVO.Create(52.0, 13.0),
            endCoordinate: CoordinateVO.Create(53.0, 14.0),
            startPlace: null,
            endPlace: null,
            startDate: DateTime.UtcNow.AddDays(1),
            freeSeats: 3,
            isSeatsFeatureEnabled: false,
            image: null,
            occupiedSeatsByLeader: null,
            driverPrice: 100);

        // Assert
        Assert.Throws<DriverProfileEmptyException>(act);
    }

    [Fact]
    public void ShouldThrowTooSmallException_WhenDriverPriceIsNegative()
    {
        // Arrange
        var leader = new UserBuilder()
            .WithCarModel()
            .Build();
        const int driverPrice = -100;

        // Act
        Action act = () => Request.CreateAsDriver(
            leader: leader,
            startCoordinate: CoordinateVO.Create(52.0, 13.0),
            endCoordinate: CoordinateVO.Create(53.0, 14.0),
            startPlace: null,
            endPlace: null,
            startDate: DateTime.UtcNow.AddDays(1),
            freeSeats: 3,
            isSeatsFeatureEnabled: false,
            image: null,
            occupiedSeatsByLeader: null,
            driverPrice: driverPrice);

        // Assert
        var exception = Assert.Throws<TooSmallException>(act);

        Assert.Equal(nameof(driverPrice), exception.Field);
    }

    [Fact]
    public void ShouldThrowTooLargeException_WhenFreeSeatsMoreThanMaxAllowed()
    {
        // Arrange
        var leader = new UserBuilder()
            .WithCarModel()
            .Build();

        // Act
        Action act = () => Request.CreateAsDriver(
            leader: leader,
            startCoordinate: CoordinateVO.Create(52.0, 13.0),
            endCoordinate: CoordinateVO.Create(53.0, 14.0),
            startPlace: null,
            endPlace: null,
            startDate: DateTime.UtcNow.AddDays(1),
            freeSeats: 5,
            isSeatsFeatureEnabled: false,
            image: null,
            occupiedSeatsByLeader: null,
            driverPrice: 100);

        // Assert
        var exception = Assert.Throws<TooLargeException>(act);

        Assert.Equal(nameof(Request.FreeSeats), exception.Field);
    }

    [Fact]
    public void ShouldThrowTooSmallException_WhenFreeSeatsIsZero()
    {
        // Arrange
        var leader = new UserBuilder()
            .WithCarModel()
            .Build();

        // Act
        Action act = () => Request.CreateAsDriver(
            leader: leader,
            startCoordinate: CoordinateVO.Create(52.0, 13.0),
            endCoordinate: CoordinateVO.Create(53.0, 14.0),
            startPlace: null,
            endPlace: null,
            startDate: DateTime.UtcNow.AddDays(1),
            freeSeats: 0,
            isSeatsFeatureEnabled: false,
            image: null,
            occupiedSeatsByLeader: null,
            driverPrice: 100);

        // Assert
        var exception = Assert.Throws<TooSmallException>(act);

        Assert.Equal(nameof(Request.FreeSeats), exception.Field);
    }

    [Fact]
    public void ShouldThrowTooSmallException_WhenFreeSeatsIsNegative()
    {
        // Arrange
        var leader = new UserBuilder()
            .WithCarModel()
            .Build();

        // Act
        Action act = () => Request.CreateAsDriver(
            leader: leader,
            startCoordinate: CoordinateVO.Create(52.0, 13.0),
            endCoordinate: CoordinateVO.Create(53.0, 14.0),
            startPlace: null,
            endPlace: null,
            startDate: DateTime.UtcNow.AddDays(1),
            freeSeats: -1,
            isSeatsFeatureEnabled: false,
            image: null,
            occupiedSeatsByLeader: null,
            driverPrice: 100);

        // Assert
        var exception = Assert.Throws<TooSmallException>(act);

        Assert.Equal(nameof(Request.FreeSeats), exception.Field);
    }

    [Fact]
    public void ShouldThrowWrongOccupiedSeatsCountException_WhenSeatsFeatureEnabledAndOccupiedSeatsCountIsWrong()
    {
        // Arrange
        var leader = new UserBuilder()
            .WithCarModel()
            .Build();

        var occupiedSeatsByLeader = Array.Empty<CarSeat>();

        // Act
        Action act = () => Request.CreateAsDriver(
            leader: leader,
            startCoordinate: CoordinateVO.Create(52.0, 13.0),
            endCoordinate: CoordinateVO.Create(53.0, 14.0),
            startPlace: null,
            endPlace: null,
            startDate: DateTime.UtcNow.AddDays(1),
            freeSeats: 3,
            isSeatsFeatureEnabled: true,
            image: null,
            occupiedSeatsByLeader: occupiedSeatsByLeader,
            driverPrice: 100);

        // Assert
        Assert.Throws<WrongOccupiedSeatsCountException>(act);
    }

    [Fact]
    public void ShouldThrowWrongOccupiedSeatsCountException_WhenSeatsFeatureEnabledAndOccupiedSeatsAreNull()
    {
        // Arrange
        var leader = new UserBuilder()
            .WithCarModel()
            .Build();

        // Act
        Action act = () => Request.CreateAsDriver(
            leader: leader,
            startCoordinate: CoordinateVO.Create(52.0, 13.0),
            endCoordinate: CoordinateVO.Create(53.0, 14.0),
            startPlace: null,
            endPlace: null,
            startDate: DateTime.UtcNow.AddDays(1),
            freeSeats: 3,
            isSeatsFeatureEnabled: true,
            image: null,
            occupiedSeatsByLeader: null,
            driverPrice: 100);

        // Assert
        Assert.Throws<WrongOccupiedSeatsCountException>(act);
    }

    [Fact]
    public void ShouldThrowTooYearlyException_WhenStartDateIsInPast()
    {
        // Arrange
        var leader = new UserBuilder()
            .WithCarModel()
            .Build();

        // Act
        Action act = () => Request.CreateAsDriver(
            leader: leader,
            startCoordinate: CoordinateVO.Create(52.0, 13.0),
            endCoordinate: CoordinateVO.Create(53.0, 14.0),
            startPlace: null,
            endPlace: null,
            startDate: DateTime.UtcNow.AddSeconds(-1),
            freeSeats: 3,
            isSeatsFeatureEnabled: false,
            image: null,
            occupiedSeatsByLeader: null,
            driverPrice: 100);

        // Assert
        Assert.Throws<TooYearlyException>(act);
    }

    [Fact]
    public void ShouldThrowTooLateException_WhenStartDateMoreThanOneMonthFromNow()
    {
        // Arrange
        var leader = new UserBuilder()
            .WithCarModel()
            .Build();

        // Act
        Action act = () => Request.CreateAsDriver(
            leader: leader,
            startCoordinate: CoordinateVO.Create(52.0, 13.0),
            endCoordinate: CoordinateVO.Create(53.0, 14.0),
            startPlace: null,
            endPlace: null,
            startDate: DateTime.UtcNow.AddMonths(1).AddDays(1),
            freeSeats: 3,
            isSeatsFeatureEnabled: false,
            image: null,
            occupiedSeatsByLeader: null,
            driverPrice: 100);

        // Assert
        Assert.Throws<TooLateException>(act);
    }

    [Fact]
    public void ShouldCreateRequest_WhenDataIsValidAndSeatsFeatureDisabled()
    {
        // Arrange
        var leader = new UserBuilder()
            .WithCarModel()
            .Build();

        var startCoordinate = CoordinateVO.Create(52.0, 13.0);
        var endCoordinate = CoordinateVO.Create(53.0, 14.0);
        var startDate = DateTime.UtcNow.AddDays(1);
        const int freeSeats = 3;
        const double driverPrice = 100;

        // Act
        var request = Request.CreateAsDriver(
            leader: leader,
            startCoordinate: startCoordinate,
            endCoordinate: endCoordinate,
            startPlace: null,
            endPlace: null,
            startDate: startDate,
            freeSeats: freeSeats,
            isSeatsFeatureEnabled: false,
            image: null,
            occupiedSeatsByLeader: null,
            driverPrice: driverPrice);

        // Assert
        Assert.Equal(leader.Id, request.LeaderId);
        Assert.Equal(leader, request.Leader);
        Assert.Equal(startCoordinate, request.StartCoordinate);
        Assert.Equal(endCoordinate, request.EndCoordinate);
        Assert.Equal(startDate, request.StartDate);
        Assert.Equal(freeSeats, request.FreeSeats);
        Assert.Equal(RequestType.ByDriver, request.RequestType);
        Assert.Equal(driverPrice, request.DriverPrice);
        Assert.False(request.IsSeatsFeatureEnabled);
        Assert.False(request.IsDriverSearchFeatureEnabled);
        Assert.Null(request.OccupiedSeatsByLeader);
        Assert.Empty(request.Participants);
        Assert.Empty(request.RequestDriverCandidates);
    }

    [Fact]
    public void ShouldCreateRequest_WhenDataIsValidAndSeatsFeatureEnabled()
    {
        // Arrange
        var leader = new UserBuilder()
            .WithCarModel()
            .Build();

        var occupiedSeatsByLeader = Enum.GetValues<CarSeat>()
            .Take(1)
            .ToArray();

        var startDate = DateTime.UtcNow.AddDays(1);

        // Act
        var request = Request.CreateAsDriver(
            leader: leader,
            startCoordinate: CoordinateVO.Create(52.0, 13.0),
            endCoordinate: CoordinateVO.Create(53.0, 14.0),
            startPlace: null,
            endPlace: null,
            startDate: startDate,
            freeSeats: 3,
            isSeatsFeatureEnabled: true,
            image: null,
            occupiedSeatsByLeader: occupiedSeatsByLeader,
            driverPrice: 100);

        // Assert
        Assert.True(request.IsSeatsFeatureEnabled);
        Assert.Equal(occupiedSeatsByLeader, request.OccupiedSeatsByLeader);
    }

    [Fact]
    public void ShouldCreateRequest_WhenDriverPriceIsNull()
    {
        // Arrange
        var leader = new UserBuilder()
            .WithCarModel()
            .Build();

        // Act
        var request = Request.CreateAsDriver(
            leader: leader,
            startCoordinate: CoordinateVO.Create(52.0, 13.0),
            endCoordinate: CoordinateVO.Create(53.0, 14.0),
            startPlace: null,
            endPlace: null,
            startDate: DateTime.UtcNow.AddDays(1),
            freeSeats: 3,
            isSeatsFeatureEnabled: false,
            image: null,
            occupiedSeatsByLeader: null,
            driverPrice: null);

        // Assert
        Assert.Null(request.DriverPrice);
    }
    
    [Fact]
    public void ShouldThrowSameStartEndPlaceException_WhenStartPlaceEqualsEndPlace()
    {
        // Arrange
        var leader = new UserBuilder().WithCarModel().Build();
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
}