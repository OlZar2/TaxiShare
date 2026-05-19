using TS.Domain.Shared.Abstractions;
using TS.Domain.Shared.Exceptions;

namespace TS.Domain.RequestDomain.ValueObjects;

public class CoordinateVO : ValueObject
{
    public double Latitude  { get; }
    public double Longitude { get; }

    private CoordinateVO(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }

    public static CoordinateVO Create(double latitude, double longitude)
    {
        switch (latitude)
        {
            case < -180:
                throw new TooSmallException(nameof(Latitude));
            case > 180:
                throw new TooLargeException(nameof(Latitude));
        }

        switch (longitude)
        {
            case < -180:
                throw new TooSmallException(nameof(Longitude));
            case > 180:
                throw new TooLargeException(nameof(Longitude));
        }

        return new CoordinateVO(latitude, longitude);
    }

    public override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Latitude;
        yield return Longitude;
    }
}