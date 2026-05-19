using TS.App.Interfaces.Repositories;
using TS.Domain.RequestDomain;
using TS.Persistence.Context;

namespace TS.Persistence.Repositories;

public class EFRequestDriverCandidatesRepository(ApplicationDbContext context) : IRequestDriverCandidatesRepository
{
    public async Task DeleteCandidatesAsync(RequestDriverCandidate[] candidates, CancellationToken ct)
    {
        context.RequestDriverCandidates.RemoveRange(candidates);
        await context.SaveChangesAsync(ct);
    }
}