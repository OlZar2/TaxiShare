using TS.App.Interfaces.Cache;
using TS.App.RequestLogic.DTOs;
using TS.App.RequestLogic.Interfaces;
using TS.App.Shared.DTOs;
using TS.Domain.RequestDomain.Enums;

namespace TS.App.RequestLogic.Implementations;

public class CachedRequestService(
    IRequestService inner,
    IRequestCacheService cache) : IRequestService
{
    private readonly SemaphoreSlim _doubleCheckLock = new(1, 1);
    
    public async Task JoinRequestAsync(Guid userId, Guid requestId, CarSeat? carSeat, CancellationToken ct)
    {
        await inner.JoinRequestAsync(userId, requestId, carSeat, ct);
        await cache.InvalidateAsync(ct);
    }

    public async Task CreateRequestAsync(CreateRequestData data, CancellationToken ct)
    {
        await inner.CreateRequestAsync(data, ct);
        await cache.InvalidateAsync(ct);
    }

    public async Task DeleteParticipantAsync(DeleteParticipantData data, CancellationToken ct)
    {
        await inner.DeleteParticipantAsync(data, ct);
        await cache.InvalidateAsync(ct);
    }

    public async Task<RequestMainListItemWithParticipantsId[]> GetForMainListWithParticipantsId(
        MainListFilter mainListFilter,
        CancellationToken ct)
    {
        var cached = await cache.GetAsync(ct);
        if (cached is not null)
            return cached;
        
        await _doubleCheckLock.WaitAsync(ct);
        try
        {
            cached = await cache.GetAsync(ct);
            if (cached is not null)
                return cached;
            
            var requests = await inner.GetForMainListWithParticipantsId(mainListFilter, ct);
            await cache.SetAsync(requests, ct);
            return requests;
        }
        finally
        {
            _doubleCheckLock.Release();
        }
    }

    public Task<RequestCardWithParticipants> GetRequestCardWithParticipants(
        Guid userId,
        Guid requestId,
        CancellationToken ct) =>
        inner.GetRequestCardWithParticipants(userId, requestId, ct);

    public Task<RequestCard> GetRequestCard(Guid requestId, Guid? currentUserId, CancellationToken ct) =>
        inner.GetRequestCard(requestId, currentUserId, ct);

    public Task<bool> IsUserInRequestAsync(Guid userId, Guid requestId, CancellationToken ct) =>
        inner.IsUserInRequestAsync(userId, requestId, ct);

    public Task<GetRequestsPaginationResult> GetUserMainListRequests(
        Guid userId,
        MyRequestsFilter myRequestsFilter,
        CancellationToken ct) =>
        inner.GetUserMainListRequests(userId, myRequestsFilter, ct);

    public Task RateParticipantAsync(RateParticipantData rateParticipantData, CancellationToken ct)
        => inner.RateParticipantAsync(rateParticipantData, ct);

    public Task ChoseCandidateAsDriver(ChooseCandidateDto chooseCandidateDto, CancellationToken ct)
        => inner.ChoseCandidateAsDriver(chooseCandidateDto, ct);

    public Task JoinAsCandidateAsync(CandidateJoinDto candidateJoinDto, CancellationToken ct)
        => inner.JoinAsCandidateAsync(candidateJoinDto, ct);

    public Task DeleteCandidate(DeleteCandidateDto deleteCandidate, CancellationToken ct)
        => inner.DeleteCandidate(deleteCandidate, ct);

    public Task<bool> IsInCandidatesAsync(Guid requestId, Guid userId, CancellationToken ct)
        => inner.IsInCandidatesAsync(requestId, userId, ct);
}