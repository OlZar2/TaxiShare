using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TS.API.Controllers.UserController.RequestModels;
using TS.API.Services.ClaimLogic.Interfaces;
using TS.App.UserLogic.DTOs;
using TS.App.UserLogic.Interfaces;
using TS.Domain.UserDomain.Enums;

namespace TS.API.Controllers.UserController;

[ApiController]
[Route("api/user")]
public class UserController(
    IUserService userService,
    IClaimService claimService) : ControllerBase
{
    [HttpGet("{userId:guid}")]
    public async Task<UserCommonInfo> GetUser(Guid userId, CancellationToken ct) =>
        await userService.GetUserInfoAsync(userId, ct);
    
    [HttpGet("for-admin")]
    [Authorize(Roles = nameof(UserRoles.Admin))]
    public async Task<UserAdminListItem[]> GetForAdmin(string? searchString, CancellationToken ct, int page = 1) =>
       await userService.GetPaginatedUsersForAdminAsync(page, searchString, ct);
    
    [HttpPost("{userId:guid}/block")]
    [Authorize(Roles = nameof(UserRoles.Admin))]
    public async Task Block(Guid userId, [FromBody] BlockUserRM request, CancellationToken ct) => 
        await userService.BlockUserAsync(userId, request.Message, ct);
    
    [HttpPost("{userId:guid}/unblock")]
    [Authorize(Roles = nameof(UserRoles.Admin))]
    public async Task Unblock(Guid userId, CancellationToken ct) => 
        await userService.UnblockUserAsync(userId, ct);

    [HttpPatch("{userId:guid}/main-info")]
    [Authorize]
    public async Task UpdateMainInfo(Guid userId, UpdateUserMainInfoDto updateUserMainInfoDto, CancellationToken ct)
    {
        var currentUserId = claimService.GetUserGuid(HttpContext.User);
        await userService.UpdateUserMainInfoAsync(userId, currentUserId, updateUserMainInfoDto, ct);
    }
    
    [HttpPatch("{userId:guid}/image")]
    [Authorize]
    public async Task UpdateAvatar(Guid userId, UpdateUserAvatarDto updateUserAvatarDto, CancellationToken ct)
    {
        var currentUserId = claimService.GetUserGuid(HttpContext.User);
        await userService.UpdateUserAvatarAsync(userId, currentUserId, updateUserAvatarDto, ct);
    }
}