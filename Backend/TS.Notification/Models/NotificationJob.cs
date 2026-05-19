using TS.App.Shared.DTOs.Notifications.Abstract;

namespace TS.Notification.Models;

public class NotificationJob
{
    public required NotificationBase Notification { get; set; }
    public int Attempt { get; set; }
}