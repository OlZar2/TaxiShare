using TS.App.AuthLogic.DTOs;

namespace TS.App.AuthLogic.Interfaces;

public interface IAuthService
{
    Task<AuthUserInfo> GetMeInfo(Guid userId, CancellationToken ct);
}