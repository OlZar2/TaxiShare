using TS.App.RequestLogic.DTOs;

namespace TS.App.Interfaces.Cache;

public interface IRequestCacheService
{
    Task<RequestMainListItemWithParticipantsId[]?> GetAsync(CancellationToken ct = default);

    Task SetAsync(RequestMainListItemWithParticipantsId[] items, CancellationToken ct = default);

    Task InvalidateAsync(CancellationToken ct = default);
}