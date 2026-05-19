
namespace TS.IdentityServices.Interfaces;

public interface IIdentityUserBlockQueryService
{
    Task<string> GetBlockingMessageByUserIdAsync(Guid userId, CancellationToken ct);

    Task<bool> HasActiveBlocksByUserId(Guid userId, CancellationToken ct);
}