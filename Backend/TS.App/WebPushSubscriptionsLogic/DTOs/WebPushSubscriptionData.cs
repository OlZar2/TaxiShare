namespace TS.App.WebPushSubscriptionsLogic.DTOs;

public record WebPushSubscriptionData(string Endpoint, string P256dh, string Auth) { }