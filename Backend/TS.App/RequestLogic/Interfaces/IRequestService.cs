using TS.App.RequestLogic.DTOs;
using TS.App.Shared.DTOs;
using TS.Domain.RequestDomain.Enums;

namespace TS.App.RequestLogic.Interfaces;

public interface IRequestService
{
    Task JoinRequestAsync(Guid userId, Guid requestId, CarSeat? carSeat, CancellationToken ct);

    Task CreateRequestAsync(CreateRequestData data, CancellationToken ct);

    Task DeleteParticipantAsync(DeleteParticipantData data, CancellationToken ct);

    Task<RequestMainListItemWithParticipantsId[]> GetForMainListWithParticipantsId(
        MainListFilter mainListFilter,
        CancellationToken ct);

    Task<RequestCardWithParticipants> GetRequestCardWithParticipants(
        Guid userId, 
        Guid requestId,
        CancellationToken ct);

    Task<RequestCard> GetRequestCard(Guid requestId, Guid? currentUserId, CancellationToken ct);

    Task<bool> IsUserInRequestAsync(Guid userId, Guid requestId, CancellationToken ct);

    Task<GetRequestsPaginationResult> GetUserMainListRequests(
        Guid userId,
        MyRequestsFilter myRequestsFilter,
        CancellationToken ct);

    Task RateParticipantAsync(
        RateParticipantData rateParticipantData,
        CancellationToken ct);

    Task ChoseCandidateAsDriver(ChooseCandidateDto chooseCandidateDto, CancellationToken ct);

    Task JoinAsCandidateAsync(CandidateJoinDto candidateJoinDto, CancellationToken ct);

    Task DeleteCandidate(DeleteCandidateDto deleteCandidate, CancellationToken ct);

    Task<bool> IsInCandidatesAsync(Guid requestId, Guid userId, CancellationToken ct);
}