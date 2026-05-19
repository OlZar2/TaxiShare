namespace TS.Notification.EventPublishers.Shared.Exceptions;

public class EmptyNotificationContentExceptions(string publisherType) : 
    Exception($"empty notification content in {publisherType}"){ }