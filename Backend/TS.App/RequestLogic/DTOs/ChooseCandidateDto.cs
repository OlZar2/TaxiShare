namespace TS.App.RequestLogic.DTOs;

public class ChooseCandidateDto
{
    public Guid RequestId { get; init; }
    public Guid CandidateId { get; init; }
    public Guid CurrentUserId { get; init; }
}