using TS.App.Interfaces.Cache;
using TS.App.PlaceLogic.DTOs;
using TS.App.PlaceLogic.Interfaces;
using TS.App.Shared.DTOs;

namespace TS.App.PlaceLogic.Implementation;

public class CachedPlaceService(IPlaceService inner, IPlacesCacheService cacheService) : IPlaceService
{
    private readonly SemaphoreSlim _doubleCheckLock = new(1, 1);
    
    public async Task<SimpleItem[]> GetSimplePlacesAsync(CancellationToken ct)
    {
        var cached = await cacheService.GetAsync(ct);
        if (cached is not null)
            return cached.Select(SimpleItem.FromPlaceOnMap).ToArray();
        
        await _doubleCheckLock.WaitAsync(ct);
        try
        {
            cached = await cacheService.GetAsync(ct);
            if (cached is not null)
                return cached.Select(SimpleItem.FromPlaceOnMap).ToArray();
            
            var places = await inner.GetPlacesOnMapAsync(ct);
            await cacheService.SetAsync(places, ct);
            return places.Select(SimpleItem.FromPlaceOnMap).ToArray();
        }
        finally
        {
            _doubleCheckLock.Release();
        }
    }

    public async Task UpdatePlacesAsync(UpdatePlaceData[] updateData, Guid creatorId, CancellationToken ct)
    {
        await inner.UpdatePlacesAsync(updateData, creatorId, ct);
        await cacheService.InvalidateAsync(ct);
    }

    public async Task<PlaceOnMap[]> GetPlacesOnMapAsync(CancellationToken ct)
    {
        var cached = await cacheService.GetAsync(ct);
        if (cached is not null)
            return cached;
        
        await _doubleCheckLock.WaitAsync(ct);
        try
        {
            cached = await cacheService.GetAsync(ct);
            if (cached is not null)
                return cached;
            
            var places = await inner.GetPlacesOnMapAsync(ct);
            await cacheService.SetAsync(places, ct);
            return places;
        }
        finally
        {
            _doubleCheckLock.Release();
        }
    }
}