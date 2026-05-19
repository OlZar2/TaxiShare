using NetTopologySuite.Geometries;
using TS.Domain.PlaceDomain;

namespace TS.App.Interfaces.Repositories;

public interface IPlaceRepository
{
    Task<Place> GetByIdAsync(Guid placeId, CancellationToken ct);
    
    Task<Place[]> GetByIdsAsync(Guid[] placeIds, CancellationToken ct);

    Task CreateAsync(Place place, CancellationToken ct);
    
    Task UpdateAsync(Place place, CancellationToken ct);

    Task<Place[]> GetAll(CancellationToken ct);

    Task<Place?> FindAreaFor(Point point, CancellationToken ct);

    Task DeleteAsync(Guid[] placeIds, CancellationToken ct);
}