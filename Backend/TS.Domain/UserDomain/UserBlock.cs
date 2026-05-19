using TS.Domain.Shared.Abstractions;
using TS.Domain.Shared.Exceptions;

namespace TS.Domain.UserDomain;

public class UserBlock : Entity
{
    public Guid UserId { get; private set; } 
    public string Message { get; private set; }

    public DateTime BlockedAt { get; private set; }
    public DateTime? UnblockedAt { get; private set; }

    private UserBlock(Guid userId, string message)
    {
        UserId = userId;
        Message = message;
        BlockedAt = DateTime.UtcNow;
    }

    public static UserBlock Create(User user, string message)
    {
        if (string.IsNullOrWhiteSpace(message))
            throw new RequiredFieldException(nameof(message));
        
        return new UserBlock(user.Id, message);
    }
    
    public void EndBlock()
    {
        if (UnblockedAt != null)
            throw new ConflictException("Block already closed");

        UnblockedAt = DateTime.UtcNow;
    }

    // EF
    private UserBlock()
    {
        
    }
}