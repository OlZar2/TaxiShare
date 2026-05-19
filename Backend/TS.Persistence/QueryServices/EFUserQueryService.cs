using Microsoft.EntityFrameworkCore;
using TS.App.AuthLogic.DTOs;
using TS.App.Interfaces.QueryServices;
using TS.App.Shared.DTOs;
using TS.App.Shared.UserExternalProvider;
using TS.App.UserLogic.DTOs;
using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain;
using TS.Domain.UserDomain.Enums;
using TS.Persistence.Context;

namespace TS.Persistence.QueryServices;

public class EFUserQueryService(ApplicationDbContext context) : IUserQueryService
{
    public async Task<AuthUserInfo> GetAuthUserInfoAsync(Guid userId, CancellationToken ct) 
    {
       return await context.Users
            .Where(u => u.Id == userId)
            .Select(u => new AuthUserInfo
            {
                Id = u.Id,
                Name = u.FullName.Name,
                Surname = u.FullName.Surname,
                ExternalAvatarUrl = u.ExternalAvatarUrl,
                CustomAvatarPath = u.Image == null ? null : u.Image.FullPath,
                Role = u.Roles[0].Name,
                ExternalProviders = u.ExternalIdentityLinks.Select(eil => eil.ProviderType).ToArray(),
                Car = u.CarModel != null ? new CarInfo
                {
                    Id = u.CarModelId!.Value,
                    Model = u.CarModel.Model,
                    Brand = u.CarModel.Brand,
                } : null,
                RatingAsDriver = u.DriverRatingCount > 0 ? u.DriverRatingSum/(double)u.DriverRatingCount : null,
                RatingAsPassenger = u.PassengerRatingCount > 0 ? u.PassengerRatingSum/(double)u.PassengerRatingCount : null,
                DriversReviews = u.DriverRatingCount,
                PassengerReviews = u.PassengerRatingCount,
            })
            .FirstOrDefaultAsync(ct) ?? throw new NotFoundException("User");
    }

    public async Task<UserAdminListItem[]> GetPaginatedUsersForAdminAsync(
        int page,
        int pageSize,
        string? searchString,
        CancellationToken ct)
    {
        var query = context.Users.Where(u => !u.Roles.Select(r => r.Name).Contains(nameof(UserRoles.Admin)));
        
        if (searchString != null)
            query = query.Where(u => (u.FullName.Name + u.FullName.Surname).Contains(searchString));
        
        return await query
            .Select(u => new UserAdminListItem
            {
                Id = u.Id,
                Name = u.FullName.Name,
                Surname = u.FullName.Surname,
                IsBlocked = context.UserBlocks.Any(b => b.UserId == u.Id && b.UnblockedAt == null),
            })
            .Skip((page - 1) * pageSize)
            .Take(pageSize + 1)
            .ToArrayAsync(ct);
    }

    public async Task<string[]> GetRolesAsync(Guid userId, CancellationToken ct)
    {
        return await context.Users
            .Where(u => u.Id == userId)
            .SelectMany(u => u.Roles)
            .Select(r => r.Name)
            .ToArrayAsync(ct);
    }

    public async Task<UserExternalProviderData[]> GetUserProvidersByUserIdAsync(Guid userId, CancellationToken ct)
    {
        return await context.Users
            .Where(u => u.Id == userId)
            .Select(u => u.ExternalIdentityLinks.Select(eil => new UserExternalProviderData
            {
                ProviderType = eil.ProviderType,
                ProviderKey = eil.ProviderKey,
                Link = eil.Link,
            }).ToArray())
            .FirstOrDefaultAsync(ct) ?? throw new NotFoundException(nameof(User));
    }
    
    public async Task<UserCommonInfo> GetUserInfoAsync(Guid userId, CancellationToken ct) 
    {
        return await context.Users
            .Where(u => u.Id == userId)
            .Select(u => new UserCommonInfo
            {
                Id = u.Id,
                Name = u.FullName.Name,
                Surname = u.FullName.Surname,
                AvatarUrl = u.Image == null ? null : u.Image.FullPath,
                Car = u.CarModel != null ? new CarInfo
                {
                    Id = u.CarModelId!.Value,
                    Model = u.CarModel.Model,
                    Brand = u.CarModel.Brand,
                } : null,
                RatingAsPassenger = u.PassengerRatingCount != 0 ? u.PassengerRatingSum / (double)u.PassengerRatingCount : null,
                RidesAsPassenger = u.PassengerRatingCount,
                RatingAsDriver = u.DriverRatingCount != 0 ? u.DriverRatingSum / (double)u.DriverRatingCount : null,
                RidesAsDriver = u.DriverRatingCount,
            })
            .FirstOrDefaultAsync(ct) ?? throw new NotFoundException("User");
    }
}