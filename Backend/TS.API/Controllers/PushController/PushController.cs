using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TS.API.Controllers.PushController.RequestModels;
using TS.API.Controllers.PushController.ResponseModels;
using TS.API.Services.ClaimLogic.Interfaces;
using TS.App.WebPushSubscriptionsLogic.DTOs;
using TS.App.WebPushSubscriptionsLogic.Interfaces;
using TS.WebPush.Options;

namespace TS.API.Controllers.PushController;

[ApiController]
[Route("api/push")]
public class PushController(
    IClaimService claimService,
    IOptions<WebPushOptions> webPushOptions,
    IWebPushService webPushService) : ControllerBase
{
    private readonly WebPushOptions _webPushOptions = webPushOptions.Value;
    
    [Authorize]
    [HttpPost("subscribe")]
    public async Task Subscribe([FromBody] WebPushSubscriptionData dto, CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);
        await webPushService.CreateWebPushSubscriptionAsync(userId, dto, ct);
    }
    
    [HttpGet("public-key")]
    public PublicKeyResponseModel GetPublicKey() => new (_webPushOptions.PublicKey);

    [Authorize]
    [HttpPost("unsubscribe")]
    public async Task Unsubscribe([FromBody] UnsubscribeRequestModel unsubscribeRequestModel, CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);
        await webPushService.Unsubscribe(userId, unsubscribeRequestModel.Endpoint, ct);
    }
}