using TS.App.AuthLogic.DTOs;
using TS.App.Shared.UserExternalProvider;
using TS.App.UserLogic.DTOs;

namespace TS.App.Interfaces.QueryServices;

public interface IUserQueryService
{
    Task<AuthUserInfo> GetAuthUserInfoAsync(Guid userId, CancellationToken ct);

    Task<UserAdminListItem[]> GetPaginatedUsersForAdminAsync(
        int page,
        int pageSize,
        string? searchString,
        CancellationToken ct);

    Task<string[]> GetRolesAsync(Guid userId, CancellationToken ct);

    Task<UserExternalProviderData[]> GetUserProvidersByUserIdAsync(Guid userId, CancellationToken ct);

    Task<UserCommonInfo> GetUserInfoAsync(Guid userId, CancellationToken ct);
}