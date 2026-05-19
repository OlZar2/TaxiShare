using TS.Domain.UserDomain;
using TS.Domain.UserDomain.Enums;
using TS.Domain.UserDomain.ValueObjects;

namespace TS.Tests.Shared;

public class UserBuilder
{
    private Guid? _id;

    private FullName _fullName = FullName.Create("Test", "User");

    private ExternalIdentityLink _provider =
        ExternalIdentityLink.Create(ProviderType.Vk, "1");

    private string? _avatarUrl;

    private List<Role> _roles = [Role.Create(nameof(UserRoles.User))];
    
    private CarModel? _carModel;

    public UserBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public UserBuilder WithFullName(string firstName, string lastName)
    {
        _fullName = FullName.Create(firstName, lastName);
        return this;
    }

    public UserBuilder WithFullName(FullName fullName)
    {
        _fullName = fullName;
        return this;
    }

    public UserBuilder WithProvider(ProviderType providerType, string externalId)
    {
        _provider = ExternalIdentityLink.Create(providerType, externalId);
        return this;
    }

    public UserBuilder WithProvider(ExternalIdentityLink provider)
    {
        _provider = provider;
        return this;
    }

    public UserBuilder WithAvatar(string? avatarUrl)
    {
        _avatarUrl = avatarUrl;
        return this;
    }

    public UserBuilder WithRole(Role role)
    {
        _roles = [role];
        return this;
    }

    public UserBuilder WithRoles(IEnumerable<Role> roles)
    {
        _roles = new List<Role>(roles);
        return this;
    }

    public UserBuilder AsUser()
    {
        _roles = [Role.Create(nameof(UserRoles.User))];
        return this;
    }

    public UserBuilder AsAdmin()
    {
        _roles = new List<Role> { Role.Create(nameof(UserRoles.Admin)) };
        return this;
    }

    public UserBuilder AddRole(Role role)
    {
        _roles.Add(role);
        return this;
    }
    
    public UserBuilder WithCarModel(CarModel? carModel = null)
    {
        _carModel = carModel ?? new CarModel();
        return this;
    }

    public User Build()
    {
        var user = User.Create(
            _fullName,
            _provider,
            _avatarUrl,
            _roles,
            _id);

        if (_carModel is not null)
        {
            user.ChangeCarModel(_carModel);
        }

        return user;
    }
}