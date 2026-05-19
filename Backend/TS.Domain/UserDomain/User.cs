using TS.Domain.ImageDomain;
using TS.Domain.RequestDomain;
using TS.Domain.RequestDomain.ValueObjects;
using TS.Domain.Shared.Abstractions;
using TS.Domain.UserDomain.ValueObjects;

namespace TS.Domain.UserDomain;

public class User : Entity
{
    private readonly List<ExternalIdentityLink> _externalIdentityLinks = [];
    private readonly List<Role> _roles = [];
    
    public FullName FullName { get; private set; }

    public IReadOnlyList<ExternalIdentityLink> ExternalIdentityLinks => _externalIdentityLinks;
    public IReadOnlyList<Role> Roles => _roles;
    
    public Guid? CarModelId { get; private set; }
    
    public CarModel? CarModel { get; private set; }

    public string? ExternalAvatarUrl { get; private set; }
    
    public Guid? ImageId { get; private set; }
    
    public ImageLink? Image { get; private set; }
    
    public int DriverRatingSum { get; private set; }
    public int DriverRatingCount { get; private set; }
    
    public int PassengerRatingSum { get; private set; }
    public int PassengerRatingCount { get; private set; }

    private User(
        FullName fullName,
        ExternalIdentityLink[] providers,
        string? externalAvatarUrl,
        List<Role> roles,
        Guid? id = null) : base(id ?? Guid.NewGuid())
    {
        FullName = fullName;
        _externalIdentityLinks = providers.ToList();
        ExternalAvatarUrl = externalAvatarUrl;
        _roles = roles;
    }

    public static User Create(
        FullName fullName,
        ExternalIdentityLink provider,
        string? avatarUrl,
        List<Role> roles,
        Guid? id = null)
    {
        return new User(fullName, [provider], avatarUrl, roles, id);
    }

    public void AddExternalIdentityLink(ExternalIdentityLink externalIdentityLink)
    {
        var sameExternalIdentityLink = _externalIdentityLinks
            .FirstOrDefault(eil => eil.ProviderType == externalIdentityLink.ProviderType);
        
        if (sameExternalIdentityLink is not null)
        {
            _externalIdentityLinks.Remove(sameExternalIdentityLink);
        }
        _externalIdentityLinks.Add(externalIdentityLink);
    }

    public void ChangeFullName(FullName fullName)
    {
        FullName = fullName;
    }

    public void ChangeCarModel(CarModel? carModel)
    {
        CarModel = carModel;
        CarModelId = carModel?.Id;
    }

    public void ChangeImage(ImageLink? image)
    {
        Image = image;
        ImageId = image?.Id;
        ExternalAvatarUrl = null;
    }

    public void RateAsPassenger(
        RatingVO newRating,
        bool isNewRateConsistent,
        ParticipantToParticipantRequestRate? existingRequestRate = null)
    {
        if(existingRequestRate?.IsConsistent == true && isNewRateConsistent)
        {
            PassengerRatingSum -= existingRequestRate.Rating.Rating;
            PassengerRatingSum += newRating.Rating;
        }
        else if(isNewRateConsistent)
        {
            PassengerRatingSum += newRating.Rating;
            PassengerRatingCount++;
        }
        else if (existingRequestRate?.IsConsistent == true && !isNewRateConsistent)
        {
            PassengerRatingSum -= existingRequestRate.Rating.Rating;
            PassengerRatingCount--;
        }
    }
    
    public void RateAsDriver(
        RatingVO newRating,
        bool isNewRateConsistent,
        ParticipantToParticipantRequestRate? existingRequestRate = null)
    {
        if (existingRequestRate?.IsConsistent == true && isNewRateConsistent)
        {
            DriverRatingSum -= existingRequestRate.Rating.Rating;
            DriverRatingSum += newRating.Rating;
        }
        else if(isNewRateConsistent)
        {
            DriverRatingSum += newRating.Rating;
            DriverRatingCount++;
        }
        else if (existingRequestRate?.IsConsistent == true && !isNewRateConsistent)
        {
            DriverRatingSum -= existingRequestRate.Rating.Rating;
            DriverRatingCount--;
        }
    }
    
    // EF
    private User() {}
}