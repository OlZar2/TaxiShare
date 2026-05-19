namespace TS.App.RequestLogic.DTOs;

public record RequestMainListItemWithParticipantsId : RequestMainListItem
{
    public required Guid LeaderId  { get; init; }
    
    public Guid? DriverId  { get; init; }

    public Guid[] CandidatesIds { get; init; } = [];
    
    public required Guid[] ParticipantsId { get; init; } = [];
}