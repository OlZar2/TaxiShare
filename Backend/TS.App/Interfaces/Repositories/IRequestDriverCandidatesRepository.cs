using TS.Domain.RequestDomain;

namespace TS.App.Interfaces.Repositories;

public interface IRequestDriverCandidatesRepository
{
    Task DeleteCandidatesAsync(RequestDriverCandidate[] candidates, CancellationToken ct);
}