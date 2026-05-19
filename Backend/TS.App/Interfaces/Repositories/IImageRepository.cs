using TS.Domain.ImageDomain;

namespace TS.App.Interfaces.Repositories;

public interface IImageRepository
{
    Task<ImageLink> GetByIdAsync(Guid id, CancellationToken ct);
    
    Task CreateAsync(ImageLink imageLink, CancellationToken ct);
}