namespace TS.API.Controllers.Request.RequestModels;

public record GetMyRequestsRM(
    int? PageSize,
    int? PageNumber,
    int? Month,
    int? Year) { }