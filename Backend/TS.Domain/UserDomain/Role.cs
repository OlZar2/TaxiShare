using TS.Domain.Shared.Abstractions;
using TS.Domain.Shared.Exceptions;

namespace TS.Domain.UserDomain;

public class Role : Entity
{
    public string Name { get; private set; }

    private Role(string name)
    {
        Name = name;
    }

    public static Role Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new RequiredFieldException(nameof(Name));

        return new Role(name);
    }
    
    // EF
    private Role() {}
}