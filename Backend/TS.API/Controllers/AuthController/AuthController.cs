using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TS.API.Services.ClaimLogic.Interfaces;
using TS.App.AuthLogic.DTOs;
using TS.App.AuthLogic.Interfaces;

namespace TS.API.Controllers.AuthController;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService, IClaimService claimService) : ControllerBase
{
    [HttpGet("me")]
    [Authorize]
    public async Task<AuthUserInfo> Me(CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);
        return await authService.GetMeInfo(userId, ct);
    }
}