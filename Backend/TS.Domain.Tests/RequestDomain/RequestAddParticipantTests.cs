using TS.Domain.RequestDomain.Enums;
using TS.Domain.RequestDomain.Exceptions;
using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain;
using TS.Tests.Shared;
namespace TS.Tests.RequestDomain;

public class RequestAddParticipantTests
{
    [Fact]
    public void ShouldAddUser_WhenNoSeatsFeatureAndNotLeaderAndNotDuplicate()
    {
        // Arrange
        var request = new RequestBuilder()
            .BuildAsUser();

        var user = new UserBuilder()
            .Build();

        // Act
        request.AddParticipant(user, DateTime.UtcNow);

        // Assert
        Assert.Single(request.Participants);
        Assert.Contains(request.Participants, p => p.UserId == user.Id);
    }
    
    [Fact]
    public void ShouldThrowRequiredFieldExceptionForCarSeat_WhenSeatsEnabledAndCarSeatIsNull()
    {
        // Arrange
        var request = new RequestBuilder()
            .WithOccupiedSeatsByLeader([CarSeat.FrontRight])
            .BuildAsUser();

        var user = new UserBuilder().Build();

        // Act
        var exception = Assert.Throws<RequiredFieldException>(
            () => request.AddParticipant(user, DateTime.UtcNow));

        // Assert
        Assert.Equal(nameof(CarSeat), exception.Field);
    }
    
    [Fact]
    public void ShouldThrowOccupiedSeatException_WhenSeatIsOccupiedByLeader()
    {
        // Arrange
        const CarSeat occupiedSeatByLeader = CarSeat.FrontRight;
        
        var request = new RequestBuilder()
            .WithOccupiedSeatsByLeader([occupiedSeatByLeader])
            .BuildAsUser();

        var user = new UserBuilder().Build();

        // Act & Assert
        Assert.Throws<OccupiedSeatException>(
            () => request.AddParticipant(user, DateTime.UtcNow, occupiedSeatByLeader));
    }
    
    [Fact]
    public void ShouldThrowOccupiedSeatException_WhenSeatIsOccupiedByParticipant()
    {
        // Arrange
        const CarSeat occupiedSeatByLeader = CarSeat.FrontRight;
        const CarSeat occupiedSeatByParticipant = CarSeat.RearLeft;
        
        var request = new RequestBuilder()
            .WithOccupiedSeatsByLeader([occupiedSeatByLeader])
            .BuildAsUser();

        var requestParticipant = new UserBuilder().Build();
        request.AddParticipant(requestParticipant, DateTime.UtcNow, occupiedSeatByParticipant);
        
        var user = new UserBuilder().Build();

        // Act & Assert
        Assert.Throws<OccupiedSeatException>(
            () => request.AddParticipant(user, DateTime.UtcNow, occupiedSeatByParticipant));
    }

    [Fact]
    public void ShouldThrowJoinedInOtherRoleException_WhenAlreadyJoinedAsDriverCandidate()
    {
        // Arrange
        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var carModel = new CarModel();
        var user = new UserBuilder().Build();
        user.ChangeCarModel(carModel);

        var timeMock = DateTime.UtcNow;

        request.AddCandidate(user, 100, timeMock);
        
        // Act & Assert
        Assert.Throws<JoinedInOtherRoleException>(() => request.AddParticipant(user, timeMock));
    }
    
    [Fact]
    public void ShouldThrowNotEnoughSeatsException_WhenNoFreeSeatsLeft()
    {
        // Arrange
        var joiningTime = DateTime.UtcNow;
        const int freeSeats = 2;
        
        var request = new RequestBuilder()
            .WithFreeSeats(freeSeats)
            .BuildAsUser();
        
        for (var i = 0; i < freeSeats; i++)
        {
            var participant = new UserBuilder().Build();

            request.AddParticipant(participant, joiningTime);
        }

        var oneMoreUser = new UserBuilder()
            .AsUser()
            .Build();

        // Act & Assert
        Assert.Throws<NotEnoughSeatsException>(() => request.AddParticipant(oneMoreUser, joiningTime));
    }
    
    [Fact]
    public void ShouldThrowAlreadyJoinedException_WhenUserIsLeader()
    {
        // Arrange
        var leader = new UserBuilder().Build();
        var joiningTime = DateTime.UtcNow;

        var request = new RequestBuilder()
            .WithLeader(leader)
            .BuildAsUser();

        // Act & Assert
        Assert.Throws<AlreadyJoinedException>(() => request.AddParticipant(leader, joiningTime));
    }
    
    [Fact]
    public void AddParticipant_Should_Throw_AlreadyJoinedException_When_User_Already_In_Participants()
    {
        // Arrange
        var joiningTime = DateTime.UtcNow;
        
        var request = new RequestBuilder()
            .WithFreeSeats(3)
            .BuildAsUser();

        var user = new UserBuilder()
            .AsUser()
            .Build();

        request.AddParticipant(user, joiningTime);

        // Act & Assert
        Assert.Throws<AlreadyJoinedException>(() => request.AddParticipant(user, joiningTime));
    }
}