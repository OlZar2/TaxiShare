using NetTopologySuite.Geometries;
using TS.App.Interfaces.QueryServices;
using TS.App.Interfaces.Repositories;
using TS.App.PlaceLogic.DTOs;
using TS.App.PlaceLogic.Interfaces;
using TS.App.Shared.DTOs;
using TS.Domain.PlaceDomain;
using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain.Enums;

namespace TS.App.PlaceLogic.Implementation;

public class PlaceService(
    IPlaceQueryService placeQueryService,
    GeometryFactory geometryFactory,
    IPlaceRepository placeRepository,
    IUserRepository userRepository
    ) : IPlaceService
{
    public async Task<SimpleItem[]> GetSimplePlacesAsync(CancellationToken ct)
    {
        return await placeQueryService.GetSimplePlacesAsync(ct);
    }

    public async Task UpdatePlacesAsync(UpdatePlaceData[] updateData, Guid creatorId, CancellationToken ct)
    {
        var user = await userRepository.GetByIdWithRoleAsync(creatorId, ct);
        if (!user.Roles.Select(r => r.Name).Contains(nameof(UserRoles.Admin)))
        {
            throw new NotEnoughRightsException();
        }

        var existingPlaces = await placeRepository.GetAll(ct);
        foreach (var data in updateData)
        {
            var existingPlace = existingPlaces.FirstOrDefault(p => p.Id == data.Id);
            if (existingPlace == null)
            {
                if (data.Coordinates is null)
                {
                    throw new RequiredFieldException(nameof(data.Coordinates));
                }
                if (data.Title is null)
                {
                    throw new RequiredFieldException(nameof(data.Title));
                }
                
                var coordinates = data.Coordinates
                    .Select(p => new Coordinate(p.Longitude, p.Latitude))
                    .ToArray();
                var linearRing = geometryFactory.CreateLinearRing(coordinates);
                var polygon = geometryFactory.CreatePolygon(linearRing);
                var newPlace = Place.Create(data.Title, polygon);
                await placeRepository.CreateAsync(newPlace, ct);
            }
            else
            {
                if (data.Coordinates is not null)
                {
                    var coordinates = data.Coordinates
                        .Select(p => new Coordinate(p.Longitude, p.Latitude))
                        .ToArray();
                    var linearRing = geometryFactory.CreateLinearRing(coordinates);
                    var polygon = geometryFactory.CreatePolygon(linearRing);
                    
                    existingPlace.UpdateArea(polygon);
                }
                if (data.Title is not null)
                {
                    existingPlace.UpdateTitle(data.Title);
                }
                await placeRepository.UpdateAsync(existingPlace, ct);
            }
        }
        var idsToDelete = existingPlaces
            .Select(p => p.Id)
            .Except(updateData.Select(p => p.Id))
            .ToArray();
        
        await placeRepository.DeleteAsync(idsToDelete, ct);
    }

    public async Task<PlaceOnMap[]> GetPlacesOnMapAsync(CancellationToken ct) =>
        await placeQueryService.GetPlacesOnMapAsync(ct);
}