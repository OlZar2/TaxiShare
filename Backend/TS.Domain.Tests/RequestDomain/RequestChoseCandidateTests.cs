using TS.Domain.RequestDomain.Exceptions;
using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain;
using TS.Tests.Shared;

namespace TS.Tests.RequestDomain;

public class RequestChoseCandidateTests
{
    [Fact]
    public void ShouldThrowTooLateException_WhenStartDateIsInPast()
    {
        // Arrange
        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var candidate = new UserBuilder().Build();

        var utcNowAfterStartDate = request.StartDate.AddSeconds(1);

        // Act
        Action act = () => request.ChoseCandidate(candidate, utcNowAfterStartDate);

        // Assert
        Assert.Throws<TooLateException>(act);
    }

    [Fact]
    public void ShouldThrowWrongRequestTypeException_WhenDriverSearchFeatureDisabled()
    {
        // Arrange
        var request = new RequestBuilder()
            .BuildAsUser();

        var candidate = new UserBuilder().Build();

        var utcNowBeforeStartDate = request.StartDate.AddSeconds(-1);

        // Act
        Action act = () => request.ChoseCandidate(candidate, utcNowBeforeStartDate);

        // Assert
        Assert.Throws<WrongRequestTypeException>(act);
    }

    [Fact]
    public void ShouldThrowNotFoundException_WhenCandidateDoesNotExist()
    {
        // Arrange
        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var carModel = new CarModel();

        var existingCandidate = new UserBuilder().Build();
        existingCandidate.ChangeCarModel(carModel);

        var unknownCandidate = new UserBuilder().Build();
        unknownCandidate.ChangeCarModel(carModel);

        var utcNowBeforeStartDate = request.StartDate.AddSeconds(-1);

        request.AddCandidate(existingCandidate, 100, utcNowBeforeStartDate);

        // Act
        Action act = () => request.ChoseCandidate(unknownCandidate, utcNowBeforeStartDate);

        // Assert
        Assert.Throws<NotFoundException>(act);
    }

    [Fact]
    public void ShouldChooseCandidate_WhenCandidateExists()
    {
        // Arrange
        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var carModel = new CarModel();
        var candidate = new UserBuilder().Build();
        candidate.ChangeCarModel(carModel);

        var utcNowBeforeStartDate = request.StartDate.AddSeconds(-1);

        request.AddCandidate(candidate, 100, utcNowBeforeStartDate);

        // Act
        request.ChoseCandidate(candidate, utcNowBeforeStartDate);

        // Assert
        var chosenCandidate = Assert.Single(request.RequestDriverCandidates);

        Assert.Equal(candidate.Id, chosenCandidate.DriverId);
        Assert.True(chosenCandidate.IsChosen);
    }

    [Fact]
    public void ShouldRemoveOtherCandidates_WhenCandidateChosen()
    {
        // Arrange
        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var carModel = new CarModel();

        var firstCandidate = new UserBuilder().Build();
        firstCandidate.ChangeCarModel(carModel);

        var secondCandidate = new UserBuilder().Build();
        secondCandidate.ChangeCarModel(carModel);

        var thirdCandidate = new UserBuilder().Build();
        thirdCandidate.ChangeCarModel(carModel);

        var utcNowBeforeStartDate = request.StartDate.AddSeconds(-1);

        request.AddCandidate(firstCandidate, 100, utcNowBeforeStartDate);
        request.AddCandidate(secondCandidate, 200, utcNowBeforeStartDate);
        request.AddCandidate(thirdCandidate, 300, utcNowBeforeStartDate);

        // Act
        request.ChoseCandidate(secondCandidate, utcNowBeforeStartDate);

        // Assert
        var chosenCandidate = Assert.Single(request.RequestDriverCandidates);

        Assert.Equal(secondCandidate.Id, chosenCandidate.DriverId);
        Assert.True(chosenCandidate.IsChosen);
    }

    [Fact]
    public void ShouldNotRemoveCandidates_WhenCandidateDoesNotExist()
    {
        // Arrange
        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var carModel = new CarModel();

        var firstCandidate = new UserBuilder().Build();
        firstCandidate.ChangeCarModel(carModel);

        var secondCandidate = new UserBuilder().Build();
        secondCandidate.ChangeCarModel(carModel);

        var unknownCandidate = new UserBuilder().Build();
        unknownCandidate.ChangeCarModel(carModel);

        var utcNowBeforeStartDate = request.StartDate.AddSeconds(-1);

        request.AddCandidate(firstCandidate, 100, utcNowBeforeStartDate);
        request.AddCandidate(secondCandidate, 200, utcNowBeforeStartDate);

        // Act
        Action act = () => request.ChoseCandidate(unknownCandidate, utcNowBeforeStartDate);

        // Assert
        Assert.Throws<NotFoundException>(act);

        Assert.Equal(2, request.RequestDriverCandidates.Count);
        Assert.Contains(request.RequestDriverCandidates, c => c.DriverId == firstCandidate.Id);
        Assert.Contains(request.RequestDriverCandidates, c => c.DriverId == secondCandidate.Id);
        Assert.DoesNotContain(request.RequestDriverCandidates, c => c.IsChosen);
    }
}