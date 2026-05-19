namespace TS.App.RequestLogic.DTOs;

public class RateDriverData
{
    public Guid RequestId { get; init; }
    public Guid CurrentUserId { get; init; }
    public int Rate { get; init; }
}