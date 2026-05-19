using Microsoft.AspNetCore.SignalR;
using TS.API.WebSocket.Hubs;
using TS.App.Shared.DTOs.Notifications;
using TS.Notification.Interfaces;

namespace TS.API.WebSocket.Senders;

public class SignalRNotificationSender(IHubContext<NotificationsHub> hubContext) : IWebSocketNotificationSender
{
    public async Task SendToUserAsync(WebSocketNotification webSocketNotification, CancellationToken ct)
    {
        await hubContext.Clients
            .User(webSocketNotification.UserId.ToString())
            .SendAsync("ReceiveNotification", webSocketNotification, ct);
    }
}