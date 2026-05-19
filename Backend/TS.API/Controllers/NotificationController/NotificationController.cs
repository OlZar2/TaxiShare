using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TS.API.Services.ClaimLogic.Interfaces;
using TS.App.Shared.DTOs.Notifications;
using TS.Notification.Services.Interfaces;

namespace TS.API.Controllers.NotificationController;

[Route("api/notification")]
public class NotificationController(
    INotificationService notificationService,
    IClaimService claimService) : ControllerBase
{
    [Authorize]
    [HttpGet]
    public async Task<NotificationInfo[]> GetNotifications(CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);
        return await notificationService.GetPublishedNotifications(userId, ct);
    }
    
    [Authorize]
    [HttpPost("read")]
    public async Task MarkAsRead(CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);
        await notificationService.MarkPublishedAsRead(userId, ct);
    }
    
    [Authorize]
    [HttpPost("read/{id:guid}")]
    public async Task MarkAsRead(Guid id, CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);
        await notificationService.MarkPublishedAsRead(userId, ct);
    }
}