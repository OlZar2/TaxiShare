using TS.Domain.NotificationsDomain;
using TS.Domain.NotificationsDomain.Enums;

namespace TS.Tests.NotificationDomain;

public sealed class TaxiShareNotificationTests
{
    [Fact]
    public void Create_ShouldCreateNotification_WhenPublishedIsFalse()
    {
        // Arrange
        var id = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var entityId = Guid.NewGuid();
        var plannedAt = DateTime.UtcNow.AddHours(1);
        var type = TaxiShareNotificationType.UnratedRequest;

        // Act
        var notification = TaxiShareNotification.Create(
            userId: userId,
            type: type,
            entityId: entityId,
            published: false,
            plannedAt: plannedAt,
            id: id);

        // Assert
        Assert.NotNull(notification);
        Assert.Equal(id, notification.Id);
        Assert.Equal(userId, notification.UserId);
        Assert.Equal(entityId, notification.EntityId);
        Assert.Equal(type, notification.Type);
        Assert.Equal(plannedAt, notification.PlannedAt);

        Assert.False(notification.IsRead);
        Assert.False(notification.IsProcessed);
        Assert.False(notification.Published);
        Assert.Null(notification.PublishedAt);
    }

    [Fact]
    public void Create_ShouldCreateNotification_WhenPublishedIsTrue()
    {
        // Arrange
        var id = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var entityId = Guid.NewGuid();
        var plannedAt = DateTime.UtcNow.AddHours(1);
        var type = TaxiShareNotificationType.UnratedRequest;

        var beforeCreate = DateTime.UtcNow;

        // Act
        var notification = TaxiShareNotification.Create(
            userId: userId,
            type: type,
            entityId: entityId,
            published: true,
            plannedAt: plannedAt,
            id: id);

        var afterCreate = DateTime.UtcNow;

        // Assert
        Assert.NotNull(notification);
        Assert.Equal(id, notification.Id);
        Assert.Equal(userId, notification.UserId);
        Assert.Equal(entityId, notification.EntityId);
        Assert.Equal(type, notification.Type);
        Assert.Equal(plannedAt, notification.PlannedAt);

        Assert.False(notification.IsRead);
        Assert.False(notification.IsProcessed);
        Assert.True(notification.Published);

        Assert.NotNull(notification.PublishedAt);
        Assert.InRange(notification.PublishedAt.Value, beforeCreate, afterCreate);
    }

    [Fact]
    public void Create_ShouldGenerateId_WhenIdIsNotProvided()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var entityId = Guid.NewGuid();

        // Act
        var notification = TaxiShareNotification.Create(
            userId: userId,
            type: TaxiShareNotificationType.UnratedRequest,
            entityId: entityId,
            published: false,
            plannedAt: null);

        // Assert
        Assert.NotEqual(Guid.Empty, notification.Id);
    }

    [Fact]
    public void Create_ShouldUseProvidedId_WhenIdIsProvided()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var notification = TaxiShareNotification.Create(
            userId: Guid.NewGuid(),
            type: TaxiShareNotificationType.UnratedRequest,
            entityId: Guid.NewGuid(),
            published: false,
            plannedAt: null,
            id: id);

        // Assert
        Assert.Equal(id, notification.Id);
    }

    [Fact]
    public void Create_ShouldAllowNullPlannedAt()
    {
        // Arrange
        DateTime? plannedAt = null;

        // Act
        var notification = TaxiShareNotification.Create(
            userId: Guid.NewGuid(),
            type: TaxiShareNotificationType.UnratedRequest,
            entityId: Guid.NewGuid(),
            published: false,
            plannedAt: plannedAt);

        // Assert
        Assert.Null(notification.PlannedAt);
    }

    [Fact]
    public void Process_ShouldMarkNotificationAsProcessed()
    {
        // Arrange
        var notification = CreateUnpublishedNotification();

        // Act
        notification.Process();

        // Assert
        Assert.True(notification.IsProcessed);
    }

    [Fact]
    public void Process_ShouldBeIdempotent()
    {
        // Arrange
        var notification = CreateUnpublishedNotification();

        // Act
        notification.Process();
        notification.Process();

        // Assert
        Assert.True(notification.IsProcessed);
    }

    [Fact]
    public void Process_ShouldNotChangeReadOrPublishState()
    {
        // Arrange
        var notification = CreateUnpublishedNotification();

        // Act
        notification.Process();

        // Assert
        Assert.True(notification.IsProcessed);
        Assert.False(notification.IsRead);
        Assert.False(notification.Published);
        Assert.Null(notification.PublishedAt);
    }

    [Fact]
    public void Publish_ShouldMarkNotificationAsPublished()
    {
        // Arrange
        var notification = CreateUnpublishedNotification();

        var beforePublish = DateTime.UtcNow;

        // Act
        notification.Publish();

        var afterPublish = DateTime.UtcNow;

        // Assert
        Assert.True(notification.Published);
        Assert.NotNull(notification.PublishedAt);
        Assert.InRange(notification.PublishedAt.Value, beforePublish, afterPublish);
    }

    [Fact]
    public void Publish_ShouldUpdatePublishedAt_WhenCalledAgain()
    {
        // Arrange
        var notification = CreateUnpublishedNotification();

        notification.Publish();
        var firstPublishedAt = notification.PublishedAt;

        Thread.Sleep(5);

        var beforeSecondPublish = DateTime.UtcNow;

        // Act
        notification.Publish();

        var afterSecondPublish = DateTime.UtcNow;

        // Assert
        Assert.True(notification.Published);
        Assert.NotNull(notification.PublishedAt);
        Assert.NotEqual(firstPublishedAt, notification.PublishedAt);
        Assert.InRange(notification.PublishedAt.Value, beforeSecondPublish, afterSecondPublish);
    }

    [Fact]
    public void Publish_ShouldNotChangeReadOrProcessedState()
    {
        // Arrange
        var notification = CreateUnpublishedNotification();

        // Act
        notification.Publish();

        // Assert
        Assert.True(notification.Published);
        Assert.False(notification.IsRead);
        Assert.False(notification.IsProcessed);
    }

    [Fact]
    public void Read_ShouldMarkNotificationAsRead()
    {
        // Arrange
        var notification = CreateUnpublishedNotification();

        // Act
        notification.Read();

        // Assert
        Assert.True(notification.IsRead);
    }

    [Fact]
    public void Read_ShouldBeIdempotent()
    {
        // Arrange
        var notification = CreateUnpublishedNotification();

        // Act
        notification.Read();
        notification.Read();

        // Assert
        Assert.True(notification.IsRead);
    }

    [Fact]
    public void Read_ShouldNotChangeProcessedOrPublishState()
    {
        // Arrange
        var notification = CreateUnpublishedNotification();

        // Act
        notification.Read();

        // Assert
        Assert.True(notification.IsRead);
        Assert.False(notification.IsProcessed);
        Assert.False(notification.Published);
        Assert.Null(notification.PublishedAt);
    }

    [Fact]
    public void ReadProcessAndPublish_ShouldAllowIndependentStateTransitions()
    {
        // Arrange
        var notification = CreateUnpublishedNotification();

        var beforePublish = DateTime.UtcNow;

        // Act
        notification.Read();
        notification.Process();
        notification.Publish();

        var afterPublish = DateTime.UtcNow;

        // Assert
        Assert.True(notification.IsRead);
        Assert.True(notification.IsProcessed);
        Assert.True(notification.Published);

        Assert.NotNull(notification.PublishedAt);
        Assert.InRange(notification.PublishedAt.Value, beforePublish, afterPublish);
    }

    private static TaxiShareNotification CreateUnpublishedNotification()
    {
        return TaxiShareNotification.Create(
            userId: Guid.NewGuid(),
            type: TaxiShareNotificationType.UnratedRequest,
            entityId: Guid.NewGuid(),
            published: false,
            plannedAt: null);
    }
}