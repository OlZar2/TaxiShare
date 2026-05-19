using TS.App.RequestLogic.DTOs;

namespace TS.App.Interfaces.QueryServices;

public interface IRequestQueryService
{
    Task<RequestMainListItemWithParticipantsId[]> GetForMainListWithParticipantsId(
        MainListFilter mainListFilter,
        CancellationToken ct);

    Task<RequestCardWithParticipants> GetRequestCardWithParticipantsAsync(
        Guid id,
        Guid currentUserId,
        CancellationToken ct);

    Task<RequestCard> GetRequestCardAsync(Guid id, Guid? userId, CancellationToken ct);
    
    Task<bool> IsUserInRequestAsync(Guid userId, Guid requestId, CancellationToken ct);
    
    Task<GetRequestsPaginationResult> GetUserMainListRequests(
        Guid userId,
        MyRequestsFilter myRequestsFilter,
        CancellationToken ct);

    Task<Guid> GetLeaderIdAsync(Guid requestId, CancellationToken ct);

    Task<RequestRatingInfo> GetRequestRatingInfoAsync(
        Guid requestId,
        Guid userId,
        CancellationToken ct);

    Task<bool> IsUserInCandidatesAsync(Guid userId, Guid requestId, CancellationToken ct);
}