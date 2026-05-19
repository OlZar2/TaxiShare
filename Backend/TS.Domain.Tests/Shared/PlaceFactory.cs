using NetTopologySuite;
using NetTopologySuite.Geometries;
using TS.Domain.PlaceDomain;

namespace TS.Tests.Shared;

public static class PlaceFactory
{
    private static readonly GeometryFactory GeometryFactory =
        NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);
    
    public static Place Create(string title = "Test place", Guid? id = null)
    {
        var coordinates = new[]
        {
            new Coordinate(0, 0),
            new Coordinate(0, 1),
            new Coordinate(1, 1),
            new Coordinate(1, 0),
            new Coordinate(0, 0)
        };

        var linearRing = GeometryFactory.CreateLinearRing(coordinates);
        var polygon = GeometryFactory.CreatePolygon(linearRing);

        return Place.Create(title, polygon, id);
    }
}