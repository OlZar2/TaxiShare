using TS.App.AuthLogic.DTOs;
using TS.App.AuthLogic.Interfaces;
using TS.App.Interfaces.QueryServices;

namespace TS.App.AuthLogic.Implementations;

public class AuthService(
    IUserQueryService userQueryService) : IAuthService
{
    public async Task<AuthUserInfo> GetMeInfo(Guid userId, CancellationToken ct) =>
        await userQueryService.GetAuthUserInfoAsync(userId, ct);
}