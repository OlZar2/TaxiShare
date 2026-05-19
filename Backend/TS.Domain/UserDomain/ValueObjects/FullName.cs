using TS.Domain.Shared.Abstractions;
using TS.Domain.Shared.Exceptions;

namespace TS.Domain.UserDomain.ValueObjects;

public class FullName : ValueObject
{
    public string Name { get; private set; }
    
    public string? Surname { get; private set; }
    
    private FullName(string name, string? surname)
    {
        Name = name;
        Surname = surname;
    }

    public static FullName Create(string name, string? surname)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new RequiredFieldException(nameof(Name));

        if (name.Length > 40)
            throw new TooLongException(nameof(Name), "Maximum length is 40 characters");

        if (surname?.Length > 50)
            throw new TooLongException(nameof(Surname), "Maximum length is 50 characters");
        
        return new FullName(name, surname);
    }
    
    public override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Name;
        yield return Surname;
    }
}