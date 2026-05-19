using Microsoft.EntityFrameworkCore;
using TS.App.Interfaces.QueryServices;
using TS.App.Shared;
using TS.Persistence.Context;

namespace TS.Persistence.QueryServices;

public class EFParticipantToParticipantRequestRateQueryService(ApplicationDbContext context) 
    : IParticipantToParticipantRequestRateQueryService
{
    public async Task<RateForModerationInfo?> GetRateForModerationInfo(Guid commentId, CancellationToken ct)
    {
        return await context.ParticipantToParticipantRequestRates
            .Where(ptp => ptp.Id == commentId)
            .Select(ptp => new RateForModerationInfo
            {
                RatedId = ptp.RatedParticipantId,
                RaterId = ptp.RaterId,
                Version = ptp.Version,
            })
            .FirstOrDefaultAsync(ct);
    }
}