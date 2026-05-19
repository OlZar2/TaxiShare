using TS.App.PlaceLogic.DTOs;

namespace TS.App.Shared.DTOs;

public class SimpleItem
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }

    public static SimpleItem FromPlaceOnMap(PlaceOnMap placeOnMap)
    {
        return new SimpleItem()
        {
            Id = placeOnMap.Id,
            Name = placeOnMap.Title
        };
    } 
}