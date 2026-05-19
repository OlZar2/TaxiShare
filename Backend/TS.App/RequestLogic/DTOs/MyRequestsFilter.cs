namespace TS.App.RequestLogic.DTOs;

public record MyRequestsFilter(int? PageSize, int? PageNumber, int? Month, int? Year);