using TS.App.PlaceLogic.DTOs;

namespace TS.App.Interfaces.Cache;

public interface IPlacesCacheService
{
    Task<PlaceOnMap[]?> GetAsync(CancellationToken ct = default);
    
    Task SetAsync(PlaceOnMap[] places, CancellationToken ct = default);

    Task InvalidateAsync(CancellationToken ct = default);
}