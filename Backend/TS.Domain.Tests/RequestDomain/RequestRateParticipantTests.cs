using TS.Domain.RequestDomain.Exceptions;
using TS.Domain.RequestDomain.ValueObjects;
using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain;
using TS.Tests.Shared;

namespace TS.Tests.RequestDomain;

public class RequestRateParticipantTests
{
    [Fact]
    public void ShouldThrowTooYearlyException_WhenRequestHasNotStartedYet()
    {
        // Arrange
        var request = new RequestBuilder()
            .BuildAsUser();

        var rating = CreateRating(5);
        var ratedUserId = Guid.NewGuid();
        var raterId = Guid.NewGuid();

        var utcNowBeforeStartDate = request.StartDate.AddSeconds(-1);

        // Act
        Action act = () => request.RateParticipant(
            rating,
            ratedUserId,
            raterId,
            isConsistent: true,
            utcNow: utcNowBeforeStartDate);

        // Assert
        Assert.Throws<TooYearlyException>(act);
    }

    [Fact]
    public void ShouldThrowNotFoundException_WhenRatedUserDoesNotExistInRequest()
    {
        // Arrange
        var request = new RequestBuilder()
            .BuildAsUser();

        var rating = CreateRating(5);
        var ratedUserId = Guid.NewGuid();
        var raterId = Guid.NewGuid();

        var utcNowAfterStartDate = request.StartDate.AddSeconds(1);

        // Act
        Action act = () => request.RateParticipant(
            rating,
            ratedUserId,
            raterId,
            isConsistent: true,
            utcNow: utcNowAfterStartDate);

        // Assert
        Assert.Throws<NotFoundException>(act);
    }

    [Fact]
    public void ShouldCreateRateAndRateAsPassenger_WhenRatedUserIsParticipant()
    {
        // Arrange
        var request = new RequestBuilder()
            .BuildAsUser();

        var ratedUser = new UserBuilder().Build();
        var raterId = request.LeaderId;

        var utcNowBeforeStartDate = request.StartDate.AddSeconds(-1);
        var utcNowAfterStartDate = request.StartDate.AddSeconds(1);

        request.AddParticipant(ratedUser, utcNowBeforeStartDate);

        var rating = CreateRating(5);

        var before = UserRatingSnapshot.Create(ratedUser);

        // Act
        var result = request.RateParticipant(
            rating,
            ratedUser.Id,
            raterId,
            isConsistent: true,
            utcNow: utcNowAfterStartDate);

        // Assert
        var createdRate = Assert.Single(request.ParticipantRequestRates);

        Assert.Equal(createdRate.Id, result.Id);
        Assert.Equal(createdRate.Version, result.Version);
        Assert.Equal(ratedUser.Id, createdRate.RatedParticipantId);
        Assert.Equal(raterId, createdRate.RaterId);

        AssertOnlyPassengerRatingChanged(before, ratedUser);
    }

    [Fact]
    public void ShouldUpdateExistingRateAndUpdatePassengerRating_WhenRateAlreadyExists()
    {
        // Arrange
        var request = new RequestBuilder()
            .BuildAsUser();

        var ratedUser = new UserBuilder().Build();
        var raterId = request.LeaderId;

        var utcNowBeforeStartDate = request.StartDate.AddSeconds(-1);
        var utcNowAfterStartDate = request.StartDate.AddSeconds(1);

        request.AddParticipant(ratedUser, utcNowBeforeStartDate);

        var firstRating = CreateRating(4);
        var secondRating = CreateRating(5);

        var firstResult = request.RateParticipant(
            firstRating,
            ratedUser.Id,
            raterId,
            isConsistent: false,
            utcNow: utcNowAfterStartDate);

        var beforeUpdate = UserRatingSnapshot.Create(ratedUser);

        // Act
        var secondResult = request.RateParticipant(
            secondRating,
            ratedUser.Id,
            raterId,
            isConsistent: true,
            utcNow: utcNowAfterStartDate);

        // Assert
        var rate = Assert.Single(request.ParticipantRequestRates);

        Assert.Equal(firstResult.Id, secondResult.Id);
        Assert.Equal(rate.Id, secondResult.Id);
        Assert.Equal(rate.Version, secondResult.Version);

        AssertOnlyPassengerRatingChanged(beforeUpdate, ratedUser);
    }

    [Fact]
    public void ShouldCreateSeparateRates_WhenDifferentRatersRateSameUser()
    {
        // Arrange
        var request = new RequestBuilder()
            .BuildAsUser();

        var ratedUser = new UserBuilder().Build();

        var firstRaterId = Guid.NewGuid();
        var secondRaterId = Guid.NewGuid();

        var utcNowBeforeStartDate = request.StartDate.AddSeconds(-1);
        var utcNowAfterStartDate = request.StartDate.AddSeconds(1);

        request.AddParticipant(ratedUser, utcNowBeforeStartDate);

        var rating = CreateRating(5);

        // Act
        request.RateParticipant(
            rating,
            ratedUser.Id,
            firstRaterId,
            isConsistent: true,
            utcNow: utcNowAfterStartDate);

        request.RateParticipant(
            rating,
            ratedUser.Id,
            secondRaterId,
            isConsistent: true,
            utcNow: utcNowAfterStartDate);

        // Assert
        Assert.Equal(2, request.ParticipantRequestRates.Count);

        Assert.Contains(request.ParticipantRequestRates, r =>
            r.RatedParticipantId == ratedUser.Id &&
            r.RaterId == firstRaterId);

        Assert.Contains(request.ParticipantRequestRates, r =>
            r.RatedParticipantId == ratedUser.Id &&
            r.RaterId == secondRaterId);
    }

    [Fact]
    public void ShouldCreateSeparateRates_WhenSameRaterRatesDifferentUsers()
    {
        // Arrange
        var request = new RequestBuilder()
            .WithFreeSeats(3)
            .BuildAsUser();

        var firstRatedUser = new UserBuilder().Build();
        var secondRatedUser = new UserBuilder().Build();

        var raterId = request.LeaderId;

        var utcNowBeforeStartDate = request.StartDate.AddSeconds(-1);
        var utcNowAfterStartDate = request.StartDate.AddSeconds(1);

        request.AddParticipant(firstRatedUser, utcNowBeforeStartDate);
        request.AddParticipant(secondRatedUser, utcNowBeforeStartDate);

        var rating = CreateRating(5);

        // Act
        request.RateParticipant(
            rating,
            firstRatedUser.Id,
            raterId,
            isConsistent: true,
            utcNow: utcNowAfterStartDate);

        request.RateParticipant(
            rating,
            secondRatedUser.Id,
            raterId,
            isConsistent: true,
            utcNow: utcNowAfterStartDate);

        // Assert
        Assert.Equal(2, request.ParticipantRequestRates.Count);

        Assert.Contains(request.ParticipantRequestRates, r =>
            r.RatedParticipantId == firstRatedUser.Id &&
            r.RaterId == raterId);

        Assert.Contains(request.ParticipantRequestRates, r =>
            r.RatedParticipantId == secondRatedUser.Id &&
            r.RaterId == raterId);
    }

    [Fact]
    public void ShouldCreateRateAndRateAsDriver_WhenRatedUserIsChosenDriverCandidate()
    {
        // Arrange
        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var driver = new UserBuilder()
            .WithCarModel()
            .Build();

        var raterId = request.LeaderId;

        var utcNowBeforeStartDate = request.StartDate.AddSeconds(-1);
        var utcNowAfterStartDate = request.StartDate.AddSeconds(1);

        request.AddCandidate(driver, 100, utcNowBeforeStartDate);
        request.ChoseCandidate(driver, utcNowBeforeStartDate);

        var rating = CreateRating(5);

        var before = UserRatingSnapshot.Create(driver);

        // Act
        var result = request.RateParticipant(
            rating,
            driver.Id,
            raterId,
            isConsistent: true,
            utcNow: utcNowAfterStartDate);

        // Assert
        var createdRate = Assert.Single(request.ParticipantRequestRates);

        Assert.Equal(createdRate.Id, result.Id);
        Assert.Equal(createdRate.Version, result.Version);
        Assert.Equal(driver.Id, createdRate.RatedParticipantId);
        Assert.Equal(raterId, createdRate.RaterId);

        AssertOnlyDriverRatingChanged(before, driver);
    }

    [Fact]
    public void ShouldThrowNotFoundException_WhenRatedUserIsCandidateButNotChosen()
    {
        // Arrange
        var request = new RequestBuilder()
            .WithDriverSearchFeature()
            .BuildAsUser();

        var driver = new UserBuilder()
            .WithCarModel()
            .Build();

        var raterId = request.LeaderId;

        var utcNowBeforeStartDate = request.StartDate.AddSeconds(-1);
        var utcNowAfterStartDate = request.StartDate.AddSeconds(1);

        request.AddCandidate(driver, 100, utcNowBeforeStartDate);

        var rating = CreateRating(5);

        // Act
        Action act = () => request.RateParticipant(
            rating,
            driver.Id,
            raterId,
            isConsistent: true,
            utcNow: utcNowAfterStartDate);

        // Assert
        Assert.Throws<NotFoundException>(act);
    }

    [Fact]
    public void ShouldCreateRateAndRateLeaderAsPassenger_WhenRatedUserIsLeaderAndRequestTypeIsByUser()
    {
        // Arrange
        var request = new RequestBuilder()
            .BuildAsUser();

        var ratedUserId = request.LeaderId;
        var raterId = Guid.NewGuid();

        var utcNowAfterStartDate = request.StartDate.AddSeconds(1);

        var rating = CreateRating(5);

        var before = UserRatingSnapshot.Create(request.Leader);

        // Act
        var result = request.RateParticipant(
            rating,
            ratedUserId,
            raterId,
            isConsistent: true,
            utcNow: utcNowAfterStartDate);

        // Assert
        var createdRate = Assert.Single(request.ParticipantRequestRates);

        Assert.Equal(createdRate.Id, result.Id);
        Assert.Equal(createdRate.Version, result.Version);
        Assert.Equal(request.LeaderId, createdRate.RatedParticipantId);
        Assert.Equal(raterId, createdRate.RaterId);

        AssertOnlyPassengerRatingChanged(before, request.Leader);
    }

    [Fact]
    public void ShouldCreateRateAndRateLeaderAsDriver_WhenRatedUserIsLeaderAndRequestTypeIsByDriver()
    {
        // Arrange
        var request = new RequestBuilder()
            .BuildAsDriver();

        var ratedUserId = request.LeaderId;
        var raterId = Guid.NewGuid();

        var utcNowAfterStartDate = request.StartDate.AddSeconds(1);

        var rating = CreateRating(5);

        var before = UserRatingSnapshot.Create(request.Leader);

        // Act
        var result = request.RateParticipant(
            rating,
            ratedUserId,
            raterId,
            isConsistent: true,
            utcNow: utcNowAfterStartDate);

        // Assert
        var createdRate = Assert.Single(request.ParticipantRequestRates);

        Assert.Equal(createdRate.Id, result.Id);
        Assert.Equal(createdRate.Version, result.Version);
        Assert.Equal(request.LeaderId, createdRate.RatedParticipantId);
        Assert.Equal(raterId, createdRate.RaterId);

        AssertOnlyDriverRatingChanged(before, request.Leader);
    }

    private static RatingVO CreateRating(int value)
    {
        return RatingVO.Create(value);
    }

    private static void AssertOnlyPassengerRatingChanged(
        UserRatingSnapshot before,
        User ratedUser)
    {
        var after = UserRatingSnapshot.Create(ratedUser);

        Assert.Equal(before.DriverRating, after.DriverRating);
        Assert.Equal(before.DriverRatesCount, after.DriverRatesCount);

        Assert.NotEqual(before.PassengerRating, after.PassengerRating);
        Assert.NotEqual(before.PassengerRatesCount, after.PassengerRatesCount);
    }

    private static void AssertOnlyDriverRatingChanged(
        UserRatingSnapshot before,
        User ratedUser)
    {
        var after = UserRatingSnapshot.Create(ratedUser);

        Assert.Equal(before.PassengerRating, after.PassengerRating);
        Assert.Equal(before.PassengerRatesCount, after.PassengerRatesCount);

        Assert.NotEqual(before.DriverRating, after.DriverRating);
        Assert.NotEqual(before.DriverRatesCount, after.DriverRatesCount);
    }

    private sealed record UserRatingSnapshot(
        int DriverRating,
        int DriverRatesCount,
        int PassengerRating,
        int PassengerRatesCount)
    {
        public static UserRatingSnapshot Create(User user)
        {
            return new UserRatingSnapshot(
                DriverRating: user.DriverRatingSum,
                DriverRatesCount: user.DriverRatingCount,
                PassengerRating: user.PassengerRatingSum,
                PassengerRatesCount: user.PassengerRatingCount);
        }
    }
}