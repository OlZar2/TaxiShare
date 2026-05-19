using TS.Domain.RequestDomain;

namespace TS.App.Interfaces.Repositories;

public interface IRequestRepository
{
    Task<Request> GetByIdAsync(Guid requestId, CancellationToken ct);
    
    Task UpdateAsync(Request request, CancellationToken cancellationToken);

    Task<Request> GetByIdWithRatesAndParticipantsWithUsersAsync(Guid requestId, CancellationToken ct);
    
    Task AddAsync(Request request, CancellationToken ct);
    
    Task RemoveAsync(Request request, CancellationToken ct);

    Task<int> GetUserActiveOrdersCountAsync(Guid userId, CancellationToken ct);

    Task<Request> GetByIdWithCandidatesAsync(Guid requestId, CancellationToken ct);

    Task<Request> GetFullRequestByIdAsync(Guid requestId, CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);
}