using TS.Domain.UserDomain;

namespace TS.App.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User> GetByIdAsync(Guid id, CancellationToken ct);

    Task<User> GetByIdWithImagesAsync(Guid id, CancellationToken ct);
    
    Task<User> GetByIdWithExternalProvidersAsync(Guid id, CancellationToken ct);

    Task<User> GetByIdWithRoleAsync(Guid userId, CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);
}