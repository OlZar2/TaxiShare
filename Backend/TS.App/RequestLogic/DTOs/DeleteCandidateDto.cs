namespace TS.App.RequestLogic.DTOs;

public class DeleteCandidateDto
{
    public required Guid CurrentUserId { get; set; }
    public required Guid RequestId { get; set; }
    public required Guid DeletingCandidateId { get; set; }
}