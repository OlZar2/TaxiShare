using Microsoft.EntityFrameworkCore;
using TS.App.Interfaces.Repositories;
using TS.Domain.ImageDomain;
using TS.Domain.Shared.Exceptions;
using TS.Persistence.Context;

namespace TS.Persistence.Repositories;

public class EFImageRepository(ApplicationDbContext context) : IImageRepository
{
    public async Task<ImageLink> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await context.ImageLinks
            .FirstOrDefaultAsync(i => i.Id == id, ct)
            ?? throw new NotFoundException(nameof(ImageLink));
    }

    public async Task CreateAsync(ImageLink imageLink, CancellationToken ct)
    {
        context.ImageLinks.Add(imageLink);
        await context.SaveChangesAsync(ct);
    }
}