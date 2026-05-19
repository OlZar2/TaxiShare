namespace TS.App.RequestLogic.DTOs;

public record RequestCardWithParticipants : RequestCard
{
    public required RequestParticipantDto Leader { get; init; }
    public required RequestParticipantDto[] Participants { get; init; }
}