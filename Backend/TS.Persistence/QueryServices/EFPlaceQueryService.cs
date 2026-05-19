using Microsoft.EntityFrameworkCore;
using TS.App.Interfaces.QueryServices;
using TS.App.PlaceLogic.DTOs;
using TS.App.Shared.DTOs;
using TS.Persistence.Context;

namespace TS.Persistence.QueryServices;

public class EFPlaceQueryService(ApplicationDbContext context) : IPlaceQueryService
{
    public async Task<SimpleItem[]> GetSimplePlacesAsync(CancellationToken ct)
    {
        return await context.Places.AsNoTracking().Select(p => new SimpleItem
        {
            Id = p.Id,
            Name = p.Title,
        }).ToArrayAsync(ct);
    }

    public async Task<PlaceOnMap[]> GetPlacesOnMapAsync(CancellationToken ct)
    {
        var places = await context.Places
            .Select(p => new
            {
                p.Id,
                p.Title,
                p.Area
            })
            .ToListAsync(ct);

        var result = places
            .Select(p => new PlaceOnMap
            {
                Id = p.Id,
                Title = p.Title,
                Coordinates = p.Area.Coordinates
                    .Select(c => new CoordinateDto
                    {
                        Latitude = c.Y,
                        Longitude = c.X
                    })
                    .ToArray()
            })
            .ToArray();

        return result;
    }
}