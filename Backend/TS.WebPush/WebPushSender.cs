using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TS.App.Interfaces.WebPush;
using TS.App.Shared.DTOs.Notifications;
using TS.App.Shared.Exceptions;
using TS.App.UserLogic.Interfaces;
using TS.WebPush.Options;
using WebPush;

namespace TS.WebPush;

public class WebPushSender(
    IOptions<WebPushOptions> webPushOptions,
    IUserService userService) : IWebPushSender
{
    private readonly VapidDetails _vapid = new (
        webPushOptions.Value.Subject,
        webPushOptions.Value.PublicKey,
        webPushOptions.Value.PrivateKey);
    
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public async Task SendAsync(
        WebPushNotification webPushNotification,
        CancellationToken ct)
    {
        var client = new WebPushClient();
        var json = JsonSerializer.Serialize(webPushNotification.Payload, JsonOptions);
        
        var subscriptionForPush = new PushSubscription(
            webPushNotification.Endpoint,
            webPushNotification.P256dh,
            webPushNotification.Auth);
        
        try
        {
            await client.SendNotificationAsync(subscriptionForPush, json, _vapid, ct);
        }
        catch (WebPushException ex) when (ex.StatusCode is HttpStatusCode.Gone or HttpStatusCode.NotFound)
        {
            await userService.DeactivateWebPushSubscriptionAsync(subscriptionForPush.Endpoint, ct);
        }
        catch (WebPushException ex)
        {
            throw new SendingException($"error sending webPush to endpoint {webPushNotification.Endpoint}", ex);
        }
    }
}