using TS.Domain.Shared.Abstractions;
using TS.Domain.Shared.Exceptions;

namespace TS.Domain.RequestDomain.ValueObjects;

public class RatingVO : ValueObject
{
    public int Rating { get; private set; }
    
    public string? Comment { get; private set; }

    private RatingVO(int rating, string? comment = null)
    {
        Rating = rating;
        Comment = comment;
    }

    public static RatingVO Create(int rating, string? text = null)
    {
        if (rating is < 0 or > 5)
        {
            throw new ArgumentOutOfRangeException(nameof(rating));
        }
        
        if (rating <= 3 && text == null)
        {
            throw new RequiredFieldException(nameof(text));
        }
        
        return new RatingVO(rating);
    }

    public override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Rating;
    }
}