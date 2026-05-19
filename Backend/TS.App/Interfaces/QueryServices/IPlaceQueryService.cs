using TS.App.PlaceLogic.DTOs;
using TS.App.Shared.DTOs;

namespace TS.App.Interfaces.QueryServices;

public interface IPlaceQueryService
{
    Task<SimpleItem[]> GetSimplePlacesAsync(CancellationToken ct);

    Task<PlaceOnMap[]> GetPlacesOnMapAsync(CancellationToken ct);
}