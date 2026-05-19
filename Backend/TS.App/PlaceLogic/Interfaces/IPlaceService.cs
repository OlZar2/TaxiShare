using TS.App.PlaceLogic.DTOs;
using TS.App.Shared.DTOs;

namespace TS.App.PlaceLogic.Interfaces;

public interface IPlaceService
{
    Task<SimpleItem[]> GetSimplePlacesAsync(CancellationToken ct);

    Task UpdatePlacesAsync(UpdatePlaceData[] updateData, Guid creatorId, CancellationToken ct);

    Task<PlaceOnMap[]> GetPlacesOnMapAsync(CancellationToken ct);
}