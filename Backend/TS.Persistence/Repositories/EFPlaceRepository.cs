using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using TS.App.Interfaces.Repositories;
using TS.Domain.PlaceDomain;
using TS.Domain.Shared.Exceptions;
using TS.Persistence.Context;

namespace TS.Persistence.Repositories;

public class EFPlaceRepository(ApplicationDbContext context) : IPlaceRepository
{
    public async Task<Place[]> GetByIdsAsync(Guid[] placeIds, CancellationToken ct)
    {
        var places = await context.Places
                .Where(p => placeIds.Contains(p.Id))
                .ToArrayAsync(ct);
        
        return places;
    }
    
    public async Task<Place[]> GetAll(CancellationToken ct)
    {
        var places = await context.Places
            .ToArrayAsync(ct);
        
        return places;
    }
    
    public async Task<Place> GetByIdAsync(Guid placeId, CancellationToken ct)
    {
        var place = await context.Places
            .FirstOrDefaultAsync(p => p.Id == placeId, ct) 
            ?? throw new NotFoundException(nameof(Place));
        
        return place;
    }

    public async Task CreateAsync(Place place, CancellationToken ct)
    {
        context.Places.Add(place);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Place place, CancellationToken ct)
    {
        context.Places.Update(place);
        await context.SaveChangesAsync(ct);
    }
    
    public async Task DeleteAsync(Guid[] placeIds, CancellationToken ct)
    {
        await context.Requests
            .Where(r => r.StartPlaceId != null && placeIds.Contains(r.StartPlaceId.Value))
            .ExecuteUpdateAsync(
                s => s.SetProperty(r => r.StartPlaceId, r => null),
                ct);
        
        await context.Requests
            .Where(r => r.EndPlaceId != null && placeIds.Contains(r.EndPlaceId.Value))
            .ExecuteUpdateAsync(
                s => s.SetProperty(r => r.EndPlaceId, r => null),
                ct);
        
        await context.Places
            .Where(p => placeIds.Contains(p.Id))
            .ExecuteDeleteAsync(ct);
    }
    
    public async Task<Place?> FindAreaFor(Point point, CancellationToken ct)
    {
        return await context.Places
            .FirstOrDefaultAsync(p => p.Area.Contains(point), ct);
    }
}