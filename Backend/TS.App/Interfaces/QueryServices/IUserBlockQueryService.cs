namespace TS.App.Interfaces.QueryServices;

public interface IUserBlockQueryService
{
    Task<int> GetActiveBlocksCountByUserId(Guid userBlock, CancellationToken ct);
}