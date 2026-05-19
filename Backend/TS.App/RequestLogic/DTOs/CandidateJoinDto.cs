namespace TS.App.RequestLogic.DTOs;

public class CandidateJoinDto
{
    public Guid UserId { get; set; }
    public Guid RequestId { get; set; }
    public int Price { get; set; }
}