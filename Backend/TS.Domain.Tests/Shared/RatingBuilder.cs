using TS.Domain.RequestDomain.ValueObjects;

namespace TS.Tests.Shared;

public class RatingBuilder
{
    private string? _reason { get; set; }
    private int _rate { get; set; }
    
    public RatingBuilder WithRate(int rate)
    {
        _rate = rate;
        return this;
    }
    
    public RatingBuilder WithReason(string reason)
    {
        _reason = reason;
        return this;
    }
    
    public RatingVO Build()
    {
        if (_rate <= 3)
        {
            return RatingVO.Create(_rate, _reason ?? "reason");
        }
        return RatingVO.Create(_rate, _reason);
    }
}