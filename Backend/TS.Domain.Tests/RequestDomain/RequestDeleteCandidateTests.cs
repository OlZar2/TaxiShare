using TS.Domain.RequestDomain.Exceptions;
using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain;
using TS.Tests.Shared;

namespace TS.Tests.RequestDomain;

public class RequestDeleteCandidateTests
{
    [Fact]
    public void ShouldThrowWrongRequestTypeException_WhenDriverSearchFeatureDisabled()
    {
        // Arrange
        var request = new RequestBuilder()
            .BuildAsUser();

        var driver = new UserBuilder().Build();

        var nowBeforeStartDate = request.StartDate.AddSeconds(-1);

        // Act
        Action act = () => request.DeleteCandidate(driver, nowBeforeStartDate);

        // Assert
        Assert.Throws<WrongRequestTypeException>(act);
    }

    [Fact]
    public void ShouldThrowTooLateToLeave_WhenNowAfterStartDate()
    {
        // Arrange
        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var driver = new UserBuilder().Build();

        var nowAfterStartDate = request.StartDate.AddSeconds(1);

        // Act
        Action act = () => request.DeleteCandidate(driver, nowAfterStartDate);

        // Assert
        Assert.Throws<TooLateToLeave>(act);
    }

    [Fact]
    public void ShouldThrowTooLateToLeave_WhenNowEqualsStartDate()
    {
        // Arrange
        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var driver = new UserBuilder().Build();

        var nowEqualsStartDate = request.StartDate;

        // Act
        Action act = () => request.DeleteCandidate(driver, nowEqualsStartDate);

        // Assert
        Assert.Throws<TooLateToLeave>(act);
    }

    [Fact]
    public void ShouldRemoveCandidate_WhenCandidateExists()
    {
        // Arrange
        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var carModel = new CarModel();

        var driver = new UserBuilder().Build();
        driver.ChangeCarModel(carModel);

        var nowBeforeStartDate = request.StartDate.AddSeconds(-1);

        request.AddCandidate(driver, 100, nowBeforeStartDate);

        // Act
        request.DeleteCandidate(driver, nowBeforeStartDate);

        // Assert
        Assert.Empty(request.RequestDriverCandidates);
    }

    [Fact]
    public void ShouldRemoveOnlySelectedCandidate_WhenSeveralCandidatesExist()
    {
        // Arrange
        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var carModel = new CarModel();

        var firstDriver = new UserBuilder().Build();
        firstDriver.ChangeCarModel(carModel);

        var secondDriver = new UserBuilder().Build();
        secondDriver.ChangeCarModel(carModel);

        var thirdDriver = new UserBuilder().Build();
        thirdDriver.ChangeCarModel(carModel);

        var nowBeforeStartDate = request.StartDate.AddSeconds(-1);

        request.AddCandidate(firstDriver, 100, nowBeforeStartDate);
        request.AddCandidate(secondDriver, 200, nowBeforeStartDate);
        request.AddCandidate(thirdDriver, 300, nowBeforeStartDate);

        // Act
        request.DeleteCandidate(secondDriver, nowBeforeStartDate);

        // Assert
        Assert.Equal(2, request.RequestDriverCandidates.Count);

        Assert.Contains(request.RequestDriverCandidates, c => c.DriverId == firstDriver.Id);
        Assert.Contains(request.RequestDriverCandidates, c => c.DriverId == thirdDriver.Id);
        Assert.DoesNotContain(request.RequestDriverCandidates, c => c.DriverId == secondDriver.Id);
    }

    [Fact]
    public void ShouldDoNothing_WhenCandidateDoesNotExist()
    {
        // Arrange
        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var carModel = new CarModel();

        var existingDriver = new UserBuilder().Build();
        existingDriver.ChangeCarModel(carModel);

        var unknownDriver = new UserBuilder().Build();
        unknownDriver.ChangeCarModel(carModel);

        var nowBeforeStartDate = request.StartDate.AddSeconds(-1);

        request.AddCandidate(existingDriver, 100, nowBeforeStartDate);

        // Act
        Action act = () => request.DeleteCandidate(unknownDriver, nowBeforeStartDate);

        // Assert
        var candidate = Assert.Single(request.RequestDriverCandidates);

        Assert.Equal(existingDriver.Id, candidate.DriverId);
        Assert.Throws<NotFoundException>(act);
    }
}