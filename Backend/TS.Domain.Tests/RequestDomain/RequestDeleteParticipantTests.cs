using TS.Domain.RequestDomain.Enums;
using TS.Domain.RequestDomain.Exceptions;
using TS.Tests.Shared;

namespace TS.Tests.RequestDomain;

public class RequestDeleteParticipantTests
{
    [Fact]
    public void ShouldRemoveUserFromParticipants_AndKeepLeader_WhenUserIsParticipant()
    {
        // Arrange
        var timeMock = DateTime.UtcNow;
        
        var request = new RequestBuilder()
            .BuildAsUser();

        var participant = new UserBuilder()
            .AsUser()
            .Build();

        request.AddParticipant(participant, timeMock);

        // Act
        request.DeleteParticipant(participant, timeMock);

        // Assert
        Assert.Empty(request.Participants);
    }
    
    [Fact]
    public void ShouldChangeLeaderToFirstParticipantAndRemoveNewLeaderFromParticipants_WhenLeaderLeaves()
    {
        // Arrange
        var leader = new UserBuilder()
            .Build();

        var request = new RequestBuilder()
            .WithLeader(leader)
            .BuildAsUser();

        var timeMock = DateTime.UtcNow;
        
        var participant1 = new UserBuilder().AsUser().Build();
        var participant2 = new UserBuilder().AsUser().Build();

        request.AddParticipant(participant1, timeMock);
        request.AddParticipant(participant2, timeMock);

        // Act
        request.DeleteParticipant(leader, timeMock);

        // Assert
        Assert.Equal(participant1.Id, request.LeaderId);
        Assert.Single(request.Participants);
        Assert.Equal(participant2.Id, request.Participants.Single().UserId);
    }
    
    [Fact]
    public void ShouldSetLeaderIdEmpty_WhenLeaderLeavesAndNoParticipants()
    {
        // Arrange
        var leader = new UserBuilder()
            .Build();

        var request = new RequestBuilder()
            .WithLeader(leader)
            .WithFreeSeats(3)
            .BuildAsUser();

        // Act
        request.DeleteParticipant(leader, DateTime.UtcNow);

        // Assert
        Assert.Empty(request.Participants);
        Assert.Equal(Guid.Empty, request.LeaderId);
        Assert.True(request.IsEmpty);
    }
    
    [Fact]
    public void ShouldThrowTooLateToLeave_WhenStartDateInPast()
    {
        // Arrange
        var request = new RequestBuilder()
            .BuildAsUser();

        var user = new UserBuilder()
            .AsUser()
            .Build();

        request.AddParticipant(user, DateTime.UtcNow);
        
        var now = request.StartDate.AddMinutes(1);

        // Act & Assert
        Assert.Throws<TooLateToLeave>(() => request.DeleteParticipant(user, now));
    }

    [Fact]
    public void ShouldChangeRequestTypeAndDecrementFreeSeats_WhenLeaderLeavesAndRequestByDriver()
    {
        // Arrange
        var creator = new UserBuilder()
            .WithCarModel()
            .Build();
        var participant = new UserBuilder()
            .Build();
        const int freeSeats = 4;
        
        var request = new RequestBuilder()
            .WithFreeSeats(freeSeats)
            .WithLeader(creator)
            .BuildAsDriver();
        
        request.AddParticipant(participant, DateTime.UtcNow);
        
        // Act
        request.DeleteParticipant(creator, DateTime.UtcNow);
        
        // Assert
        Assert.Equal(freeSeats - 1, request.FreeSeats);
        Assert.Equal(RequestType.ByUser, request.RequestType);
    }
}