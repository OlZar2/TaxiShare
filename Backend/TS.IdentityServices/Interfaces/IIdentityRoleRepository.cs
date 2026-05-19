using TS.Domain.UserDomain;
using TS.Domain.UserDomain.Enums;

namespace TS.IdentityServices.Interfaces;

public interface IIdentityRoleRepository
{
    Task<Role> GetByRoleNameAsync(UserRoles userRole, CancellationToken ct);
}