using TS.Domain.RequestDomain.Exceptions;
using TS.Domain.UserDomain;
using TS.Tests.Shared;

namespace TS.Tests.RequestDomain;

public class RequestAddCandidateTests
{
    [Fact]
    public void ShouldThrowWrongRequestTypeException_WhenDriversFeatureDisabled()
    {
        // Arrange
        const int candidatePrice = 100;
        var timeMock = DateTime.UtcNow;
        
        var request = new RequestBuilder()
            .BuildAsUser();
        
        var carModel = new CarModel();
        var user = new UserBuilder().Build();
        user.ChangeCarModel(carModel);

        // Act
        Action act = () => request.AddCandidate(user, candidatePrice, timeMock);
        
        // Assert
        Assert.Throws<WrongRequestTypeException>(act);
    }
    
    [Fact]
    public void ShouldThrowTooLateException_WhenJoinTimeAfterStartDate()
    {
        // Arrange
        const int candidatePrice = 100;
        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();
        var dateTimeAfterStart = request.StartDate.AddDays(1);
        var carModel = new CarModel();
        var user = new UserBuilder().Build();
        user.ChangeCarModel(carModel);

        // Act
        Action act = () => request.AddCandidate(user, candidatePrice, dateTimeAfterStart);
        
        // Assert
        Assert.Throws<TooLateException>(act);
    }
    
    [Fact]
    public void ShouldThrowDriverProfileEmptyException_WhenDriverHasNoCarModel()
    {
        // Arrange
        const int candidatePrice = 100;
        var utcNow = DateTime.UtcNow;

        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var driver = new UserBuilder().Build();

        // Act
        Action act = () => request.AddCandidate(driver, candidatePrice, utcNow);

        // Assert
        Assert.Throws<DriverProfileEmptyException>(act);
    }
    
    [Fact]
    public void ShouldThrowAlreadyChosenException_WhenCandidateAlreadyChosen()
    {
        // Arrange
        const int firstCandidatePrice = 100;
        const int secondCandidatePrice = 150;
        var timeMock = DateTime.UtcNow;

        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var carModel = new CarModel();

        var firstDriver = new UserBuilder().Build();
        firstDriver.ChangeCarModel(carModel);

        var secondDriver = new UserBuilder().Build();
        secondDriver.ChangeCarModel(carModel);

        request.AddCandidate(firstDriver, firstCandidatePrice, timeMock);
        request.ChoseCandidate(firstDriver, timeMock);

        // Act
        Action act = () => request.AddCandidate(secondDriver, secondCandidatePrice, timeMock);

        // Assert
        Assert.Throws<AlreadyChosenException>(act);
    }
    
    [Fact]
    public void ShouldThrowJoinedInOtherRoleException_WhenDriverAlreadyParticipant()
    {
        // Arrange
        const int candidatePrice = 100;
        var utcNow = DateTime.UtcNow;

        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var carModel = new CarModel();
        var driver = new UserBuilder().Build();
        driver.ChangeCarModel(carModel);

        request.AddParticipant(driver, utcNow);

        // Act
        Action act = () => request.AddCandidate(driver, candidatePrice, utcNow);

        // Assert
        Assert.Throws<JoinedInOtherRoleException>(act);
    }
    
    [Fact]
    public void ShouldAddCandidate_WhenDataIsValid()
    {
        // Arrange
        const int candidatePrice = 100;
        var utcNow = DateTime.UtcNow;

        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var carModel = new CarModel();
        var driver = new UserBuilder().Build();
        driver.ChangeCarModel(carModel);

        // Act
        request.AddCandidate(driver, candidatePrice, utcNow);

        // Assert
        var candidate = Assert.Single(request.RequestDriverCandidates);

        Assert.Equal(driver.Id, candidate.DriverId);
        Assert.Equal(candidatePrice, candidate.Price);
        Assert.False(candidate.IsChosen);
    }
    
    [Fact]
    public void ShouldChangeCandidatePrice_WhenCandidateAlreadyExists()
    {
        // Arrange
        const int oldPrice = 100;
        const int newPrice = 200;
        var utcNow = DateTime.UtcNow;

        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var carModel = new CarModel();
        var driver = new UserBuilder().Build();
        driver.ChangeCarModel(carModel);

        request.AddCandidate(driver, oldPrice, utcNow);

        // Act
        request.AddCandidate(driver, newPrice, utcNow);

        // Assert
        var candidate = Assert.Single(request.RequestDriverCandidates);

        Assert.Equal(driver.Id, candidate.DriverId);
        Assert.Equal(newPrice, candidate.Price);
    }
}