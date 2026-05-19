namespace TS.App.RequestLogic.DTOs;

public record MainListFilter (
    DateTime? DateFrom,
    DateTime? DateTo,
    Guid? StartPlace,
    Guid? EndPlace,
    int? PageSize,
    int? PageNumber) { }