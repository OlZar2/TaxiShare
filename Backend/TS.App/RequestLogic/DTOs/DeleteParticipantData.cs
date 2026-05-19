namespace TS.App.RequestLogic.DTOs;

public record DeleteParticipantData
{
    public required Guid CurrentUserId  { get; init; }
    
    public required Guid ParticipantId  { get; init; }
    
    public required Guid RequestId  { get; init; }
}