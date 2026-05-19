namespace TS.App.RequestLogic.DTOs;

public class GetRequestsPaginationResult
{
    public RequestMainListItemWithParticipantsId[] Requests { get; set; } = [];
    public int? Total { get; set; }
}