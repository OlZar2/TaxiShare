using TS.Domain.ImageDomain;
using TS.Domain.RequestDomain;
using TS.Domain.RequestDomain.ValueObjects;
using TS.Domain.UserDomain;
using TS.Domain.UserDomain.Enums;
using TS.Domain.UserDomain.ValueObjects;
using TS.Tests.Shared;

namespace TS.Tests.UserDomain;

public class UserTests
{
    [Fact]
    public void Create_ShouldInitializeUserWithExpectedState()
    {
        // Arrange
        var id = Guid.NewGuid();

        var fullName = FullName.Create("Ivan", "Petrov");
        var provider = ExternalIdentityLink.Create(ProviderType.Vk, "vk-123");
        var role = Role.Create(nameof(UserRoles.User));
        var avatarUrl = "https://cdn.example.com/avatar.png";

        // Act
        var user = User.Create(
            fullName,
            provider,
            avatarUrl,
            [role],
            id);

        // Assert
        Assert.Equal(id, user.Id);
        Assert.Equal(fullName, user.FullName);
        Assert.Equal(avatarUrl, user.ExternalAvatarUrl);

        Assert.Collection(user.ExternalIdentityLinks,
            link => Assert.Equal(provider, link));

        Assert.Collection(user.Roles,
            userRole => Assert.Equal(role, userRole));

        Assert.Null(user.CarModel);
        Assert.Null(user.CarModelId);

        Assert.Null(user.Image);
        Assert.Null(user.ImageId);

        Assert.Equal(0, user.DriverRatingSum);
        Assert.Equal(0, user.DriverRatingCount);
        Assert.Equal(0, user.PassengerRatingSum);
        Assert.Equal(0, user.PassengerRatingCount);
    }

    [Fact]
    public void AddExternalIdentityLink_WhenProviderTypeIsNew_ShouldAddLink()
    {
        // Arrange
        var user = new UserBuilder()
            .WithProvider(ProviderType.Vk, "vk-1")
            .Build();

        var telegramLink = ExternalIdentityLink.Create(ProviderType.Telegram, "tg-1");

        // Act
        user.AddExternalIdentityLink(telegramLink);

        // Assert
        Assert.Equal(2, user.ExternalIdentityLinks.Count);

        Assert.Contains(user.ExternalIdentityLinks,
            link => link is { ProviderType: ProviderType.Vk, ProviderKey: "vk-1" });

        Assert.Contains(user.ExternalIdentityLinks,
            link => link is { ProviderType: ProviderType.Telegram, ProviderKey: "tg-1" });
    }

    [Fact]
    public void AddExternalIdentityLink_WhenProviderTypeAlreadyExists_ShouldReplaceExistingLink()
    {
        // Arrange
        var user = new UserBuilder()
            .WithProvider(ProviderType.Vk, "old-vk-id")
            .Build();

        var newVkLink = ExternalIdentityLink.Create(ProviderType.Vk, "new-vk-id");

        // Act
        user.AddExternalIdentityLink(newVkLink);

        // Assert
        Assert.Single(user.ExternalIdentityLinks);

        var actualLink = user.ExternalIdentityLinks.Single();

        Assert.Equal(ProviderType.Vk, actualLink.ProviderType);
        Assert.Equal("new-vk-id", actualLink.ProviderKey);
    }

    [Fact]
    public void ChangeFullName_ShouldReplaceFullName()
    {
        // Arrange
        var user = new UserBuilder()
            .WithFullName("Old", "Name")
            .Build();

        var newFullName = FullName.Create("New", "Name");

        // Act
        user.ChangeFullName(newFullName);

        // Assert
        Assert.Equal(newFullName, user.FullName);
    }

    [Fact]
    public void ChangeCarModel_WhenCarModelProvided_ShouldSetCarModelAndId()
    {
        // Arrange
        var user = new UserBuilder().Build();
        var carModel = new CarModel();

        // Act
        user.ChangeCarModel(carModel);

        // Assert
        Assert.Same(carModel, user.CarModel);
        Assert.Equal(carModel.Id, user.CarModelId);
    }

    [Fact]
    public void ChangeCarModel_WhenNullProvided_ShouldClearCarModelAndId()
    {
        // Arrange
        var user = new UserBuilder()
            .WithCarModel()
            .Build();

        // Act
        user.ChangeCarModel(null);

        // Assert
        Assert.Null(user.CarModel);
        Assert.Null(user.CarModelId);
    }

    [Fact]
    public void ChangeImage_WhenImageProvided_ShouldSetImageAndClearExternalAvatarUrl()
    {
        // Arrange
        var user = new UserBuilder()
            .WithAvatar("https://external.com/avatar.png")
            .Build();

        var image = CreateImageLink();

        // Act
        user.ChangeImage(image);

        // Assert
        Assert.Same(image, user.Image);
        Assert.Equal(image.Id, user.ImageId);
        Assert.Null(user.ExternalAvatarUrl);
    }

    [Fact]
    public void ChangeImage_WhenNullProvided_ShouldClearImageAndKeepExternalAvatarUrlNull()
    {
        // Arrange
        var user = new UserBuilder()
            .WithAvatar("https://external.com/avatar.png")
            .Build();

        var image = CreateImageLink();

        user.ChangeImage(image);

        // Act
        user.ChangeImage(null);

        // Assert
        Assert.Null(user.Image);
        Assert.Null(user.ImageId);
        Assert.Null(user.ExternalAvatarUrl);
    }

    [Fact]
    public void RateAsPassenger_WhenNewRateIsConsistent_ShouldIncreaseSumAndCount()
    {
        // Arrange
        var user = new UserBuilder().Build();

        var rating = RatingVO.Create(5);

        // Act
        user.RateAsPassenger(
            newRating: rating,
            isNewRateConsistent: true);

        // Assert
        Assert.Equal(5, user.PassengerRatingSum);
        Assert.Equal(1, user.PassengerRatingCount);
    }

    [Fact]
    public void RateAsPassenger_WhenNewRateIsNotConsistentAndNoExistingRate_ShouldNotChangeRating()
    {
        // Arrange
        var user = new UserBuilder().Build();

        var rating = RatingVO.Create(5);

        // Act
        user.RateAsPassenger(
            newRating: rating,
            isNewRateConsistent: false);

        // Assert
        Assert.Equal(0, user.PassengerRatingSum);
        Assert.Equal(0, user.PassengerRatingCount);
    }

    [Fact]
    public void RateAsPassenger_WhenExistingConsistentRateIsReplacedByConsistentRate_ShouldUpdateSumButNotCount()
    {
        // Arrange
        var user = new UserBuilder().Build();

        var existingRate = CreateRequestRate(
            requestId: Guid.NewGuid(),
            ratedUserId: user.Id,
            raterUserId: Guid.NewGuid(),
            rating: 3,
            isConsistent: true);

        user.RateAsPassenger(
            newRating: new RatingBuilder().WithRate(3).Build(),
            isNewRateConsistent: true);

        // Act
        user.RateAsPassenger(
            newRating: new RatingBuilder().WithRate(5).Build(),
            isNewRateConsistent: true,
            existingRequestRate: existingRate);

        // Assert
        Assert.Equal(5, user.PassengerRatingSum);
        Assert.Equal(1, user.PassengerRatingCount);
    }

    [Fact]
    public void RateAsPassenger_WhenExistingConsistentRateBecomesInconsistent_ShouldSubtractRatingAndDecreaseCount()
    {
        // Arrange
        var user = new UserBuilder().Build();

        var existingRate = CreateRequestRate(
            requestId: Guid.NewGuid(),
            ratedUserId: user.Id,
            raterUserId: Guid.NewGuid(),
            rating: 4,
            isConsistent: true);

        user.RateAsPassenger(
            newRating: new RatingBuilder().WithRate(4).Build(),
            isNewRateConsistent: true);

        // Act
        user.RateAsPassenger(
            newRating: new RatingBuilder().WithRate(1).Build(),
            isNewRateConsistent: false,
            existingRequestRate: existingRate);

        // Assert
        Assert.Equal(0, user.PassengerRatingSum);
        Assert.Equal(0, user.PassengerRatingCount);
    }

    [Fact]
    public void RateAsPassenger_WhenExistingInconsistentRateBecomesConsistent_ShouldAddRatingAndIncreaseCount()
    {
        // Arrange
        var user = new UserBuilder().Build();

        var existingRate = CreateRequestRate(
            requestId: Guid.NewGuid(),
            ratedUserId: user.Id,
            raterUserId: Guid.NewGuid(),
            rating: 2,
            isConsistent: false);

        // Act
        user.RateAsPassenger(
            newRating: RatingVO.Create(5),
            isNewRateConsistent: true,
            existingRequestRate: existingRate);

        // Assert
        Assert.Equal(5, user.PassengerRatingSum);
        Assert.Equal(1, user.PassengerRatingCount);
    }

    [Fact]
    public void RateAsPassenger_WhenExistingInconsistentRateStaysInconsistent_ShouldNotChangeRating()
    {
        // Arrange
        var user = new UserBuilder().Build();

        var existingRate = CreateRequestRate(
            requestId: Guid.NewGuid(),
            ratedUserId: user.Id,
            raterUserId: Guid.NewGuid(),
            rating: 2,
            isConsistent: false);

        // Act
        user.RateAsPassenger(
            newRating: RatingVO.Create(5),
            isNewRateConsistent: false,
            existingRequestRate: existingRate);

        // Assert
        Assert.Equal(0, user.PassengerRatingSum);
        Assert.Equal(0, user.PassengerRatingCount);
    }

    [Fact]
    public void RateAsDriver_WhenNewRateIsConsistent_ShouldIncreaseSumAndCount()
    {
        // Arrange
        var user = new UserBuilder().Build();

        // Act
        user.RateAsDriver(
            newRating: RatingVO.Create(5),
            isNewRateConsistent: true);

        // Assert
        Assert.Equal(5, user.DriverRatingSum);
        Assert.Equal(1, user.DriverRatingCount);
    }

    [Fact]
    public void RateAsDriver_WhenNewRateIsNotConsistentAndNoExistingRate_ShouldNotChangeRating()
    {
        // Arrange
        var user = new UserBuilder().Build();

        // Act
        user.RateAsDriver(
            newRating: RatingVO.Create(5),
            isNewRateConsistent: false);

        // Assert
        Assert.Equal(0, user.DriverRatingSum);
        Assert.Equal(0, user.DriverRatingCount);
    }

    [Fact]
    public void RateAsDriver_WhenExistingConsistentRateIsReplacedByConsistentRate_ShouldUpdateSumButNotCount()
    {
        // Arrange
        var user = new UserBuilder().Build();

        var existingRate = CreateRequestRate(
            requestId: Guid.NewGuid(),
            ratedUserId: user.Id,
            raterUserId: Guid.NewGuid(),
            rating: 2,
            isConsistent: true);

        user.RateAsDriver(
            newRating: new RatingBuilder().WithRate(2).Build(),
            isNewRateConsistent: true);

        // Act
        user.RateAsDriver(
            newRating: new RatingBuilder().WithRate(5).Build(),
            isNewRateConsistent: true,
            existingRequestRate: existingRate);

        // Assert
        Assert.Equal(5, user.DriverRatingSum);
        Assert.Equal(1, user.DriverRatingCount);
    }

    [Fact]
    public void RateAsDriver_WhenExistingConsistentRateBecomesInconsistent_ShouldSubtractRatingAndDecreaseCount()
    {
        // Arrange
        var user = new UserBuilder().Build();

        var existingRate = CreateRequestRate(
            requestId: Guid.NewGuid(),
            ratedUserId: user.Id,
            raterUserId: Guid.NewGuid(),
            rating: 4,
            isConsistent: true);

        user.RateAsDriver(
            newRating: new RatingBuilder().WithRate(4).Build(),
            isNewRateConsistent: true);

        // Act
        user.RateAsDriver(
            newRating: new RatingBuilder().WithRate(1).Build(),
            isNewRateConsistent: false,
            existingRequestRate: existingRate);

        // Assert
        Assert.Equal(0, user.DriverRatingSum);
        Assert.Equal(0, user.DriverRatingCount);
    }

    [Fact]
    public void RateAsDriver_WhenExistingInconsistentRateBecomesConsistent_ShouldAddRatingAndIncreaseCount()
    {
        // Arrange
        var user = new UserBuilder().Build();

        var existingRate = CreateRequestRate(
            requestId: Guid.NewGuid(),
            ratedUserId: user.Id,
            raterUserId: Guid.NewGuid(),
            rating: 2,
            isConsistent: false);

        // Act
        user.RateAsDriver(
            newRating: RatingVO.Create(5),
            isNewRateConsistent: true,
            existingRequestRate: existingRate);

        // Assert
        Assert.Equal(5, user.DriverRatingSum);
        Assert.Equal(1, user.DriverRatingCount);
    }

    [Fact]
    public void RateAsDriver_WhenExistingInconsistentRateStaysInconsistent_ShouldNotChangeRating()
    {
        // Arrange
        var user = new UserBuilder().Build();

        var existingRate = CreateRequestRate(
            requestId: Guid.NewGuid(),
            ratedUserId: user.Id,
            raterUserId: Guid.NewGuid(),
            rating: 2,
            isConsistent: false);

        // Act
        user.RateAsDriver(
            newRating: RatingVO.Create(5),
            isNewRateConsistent: false,
            existingRequestRate: existingRate);

        // Assert
        Assert.Equal(0, user.DriverRatingSum);
        Assert.Equal(0, user.DriverRatingCount);
    }

    private static ImageLink CreateImageLink()
    {
        return ImageLink.Create("users/avatar.png", "users/avatar.png");
    }

    private static ParticipantToParticipantRequestRate CreateRequestRate(
        int rating,
        Guid ratedUserId,
        Guid raterUserId,
        Guid requestId,
        bool isConsistent)
    {
        return ParticipantToParticipantRequestRate.Create(
            new RatingBuilder().WithRate(rating).Build(),
            ratedUserId,
            raterUserId,
            requestId,
            isConsistent);
    }
}