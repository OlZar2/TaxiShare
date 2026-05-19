using Microsoft.EntityFrameworkCore;
using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain;
using TS.Domain.UserDomain.Enums;
using TS.IdentityServices.Interfaces;
using TS.Persistence.Context;

namespace TS.Persistence.Repositories;

public class EFRolesRepository(ApplicationDbContext context) : IIdentityRoleRepository
{
    public async Task<Role> GetByRoleNameAsync(UserRoles userRole, CancellationToken ct)
    {
        return await context.Roles
            .Where(r => r.Name == userRole.ToString())
            .FirstOrDefaultAsync(ct) ?? throw new NotFoundException(nameof(Role));
    }
}