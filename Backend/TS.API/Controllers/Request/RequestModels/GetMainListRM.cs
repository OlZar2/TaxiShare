namespace TS.API.Controllers.Request.RequestModels;

public record GetMainListRM (
    DateTime? DateFrom,
    DateTime? DateTo,
    Guid? StartPlace,
    Guid? EndPlace,
    int? PageSize,
    int? PageNumber) { }