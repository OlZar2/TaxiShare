using TS.Domain.UserDomain;

namespace TS.IdentityServices.DTOs;

public class UserForClaim
{
    public required Guid Id { get; set; }
    public required string[] Roles { get; set; }

    public static UserForClaim FromUser(User user)
    {
        return new UserForClaim
        {
            Id = user.Id,
            Roles = user.Roles.Select(r => r.Name).ToArray(),
        };
    }
}