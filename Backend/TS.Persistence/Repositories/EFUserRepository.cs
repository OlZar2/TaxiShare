using Microsoft.EntityFrameworkCore;
using TS.App.Interfaces.Repositories;
using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain;
using TS.Persistence.Context;

namespace TS.Persistence.Repositories;

public class EFUserRepository(ApplicationDbContext context) : IUserRepository
{
    public async Task<User> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var user = await context.Users
            .FirstOrDefaultAsync(u => u.Id == id, ct)
            ?? throw new NotFoundException(nameof(User));
        
        return user;
    }
    
    public async Task<User> GetByIdWithImagesAsync(Guid id, CancellationToken ct)
    {
        var user = await context.Users
                       .Include(u => u.Image)
                       .FirstOrDefaultAsync(u => u.Id == id, ct)
                   ?? throw new NotFoundException(nameof(User));
        
        return user;
    }

    public async Task<User> GetByIdWithExternalProvidersAsync(Guid id, CancellationToken ct)
    {
        var user = await context.Users
                       .Include(u => u.ExternalIdentityLinks)
                       .FirstOrDefaultAsync(u => u.Id == id, ct)
                   ?? throw new NotFoundException(nameof(User));
        
        return user;
    }

    public async Task<User> GetByIdWithRoleAsync(Guid userId, CancellationToken ct)
    {
        var user = await context.Users
                       .Include(u => u.Roles)
                       .FirstOrDefaultAsync(u => u.Id == userId, ct)
                   ?? throw new NotFoundException(nameof(User));
        
        return user;
    }
    
    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await context.SaveChangesAsync(ct);
    }
}