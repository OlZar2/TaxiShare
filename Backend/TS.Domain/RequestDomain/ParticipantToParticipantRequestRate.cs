using TS.Domain.RequestDomain.ValueObjects;
using TS.Domain.Shared.Abstractions;

namespace TS.Domain.RequestDomain;

public class ParticipantToParticipantRequestRate : Entity
{
    public Guid RatedParticipantId { get; private set; }
    public Guid RaterId { get; private set; }
    public Guid RequestId { get; private set; }
    public RatingVO Rating { get; private set; }
    public bool IsConsistent {get; private set;}
    public int Version { get; private set; } = 0;

    private ParticipantToParticipantRequestRate(
        RatingVO rating,
        Guid ratedUserId,
        Guid raterId,
        Guid requestId,
        bool isConsistent,
        Guid? id = null) : base(id ?? Guid.NewGuid())
    {
        RatedParticipantId = ratedUserId;
        RaterId = raterId;
        Rating = rating;
        RequestId = requestId;
        IsConsistent = isConsistent;
    }

    public static ParticipantToParticipantRequestRate Create(
        RatingVO rating,
        Guid ratedUserId,
        Guid raterId,
        Guid requestId,
        bool isConsistent,
        Guid? id = null)
    {
        return new ParticipantToParticipantRequestRate(
            rating:  rating,
            ratedUserId: ratedUserId,
            raterId: raterId,
            requestId: requestId,
            isConsistent: isConsistent,
            id: id);
    }

    public void ChangeRate(RatingVO rating, bool isConsistent)
    {
        Rating = rating;
        IsConsistent = isConsistent;
        Version++;
    }
    
    // EF
    private ParticipantToParticipantRequestRate(){}
}