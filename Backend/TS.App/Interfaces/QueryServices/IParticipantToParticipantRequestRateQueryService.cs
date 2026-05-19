using TS.App.Shared;

namespace TS.App.Interfaces.QueryServices;

public interface IParticipantToParticipantRequestRateQueryService
{
    Task<RateForModerationInfo?> GetRateForModerationInfo(Guid commentId, CancellationToken ct);
}