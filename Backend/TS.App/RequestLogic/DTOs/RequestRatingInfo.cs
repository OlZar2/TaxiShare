namespace TS.App.RequestLogic.DTOs;

public class RequestRatingInfo
{
    public int ParticipantsWithLeaderExceptSelfCount { get; init; }
    public int RatesToParticipantsCount { get; init; }
    public bool IsUserInRequest { get; init; }
    public int ParticipantsCount { get; init; }
}