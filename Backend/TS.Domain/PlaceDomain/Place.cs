using NetTopologySuite.Geometries;
using TS.Domain.Shared.Abstractions;
using TS.Domain.Shared.Exceptions;

namespace TS.Domain.PlaceDomain;

public class Place : Entity
{
    public string Title { get; private set; }
    
    public Polygon Area { get; private set; }

    private Place(string title, Polygon area, Guid? id = null) : base(id ?? Guid.NewGuid())
    {
        Title = title;
        Area = area;
    }

    public static Place Create(string title, Polygon area, Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new RequiredFieldException(nameof(Title));
        
        return new Place(title, area, id);
    }

    public void UpdateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new RequiredFieldException(nameof(Title));
        
        Title = title;
    }

    public void UpdateArea(Polygon area)
    {
        Area = area;
    }
    
    //EF
    private Place(){}
}