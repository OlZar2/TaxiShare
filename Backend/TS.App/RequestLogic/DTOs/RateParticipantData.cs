namespace TS.App.RequestLogic.DTOs;

public class RateParticipantData
{
    public Guid CurrentUserid { get; init; }
    public Guid RequestId { get; init; }
    public Guid ParticipantId { get; init; }
    public int Rate { get; init; }
    public string? Comment { get; init; }
}