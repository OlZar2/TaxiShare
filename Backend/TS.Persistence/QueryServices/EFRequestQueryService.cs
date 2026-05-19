using Microsoft.EntityFrameworkCore;
using TS.App.Interfaces.QueryServices;
using TS.App.PlaceLogic.DTOs;
using TS.App.RequestLogic.DTOs;
using TS.App.Shared.DTOs;
using TS.Domain.RequestDomain;
using TS.Domain.RequestDomain.Enums;
using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain.Enums;
using TS.Persistence.Context;

namespace TS.Persistence.QueryServices;

public class EFRequestQueryService(ApplicationDbContext context) : IRequestQueryService
{
    public async Task<RequestMainListItemWithParticipantsId[]> GetForMainListWithParticipantsId(
        MainListFilter mainListFilter,
        CancellationToken ct)
    {
        var query = context.Requests.AsQueryable();

        if (mainListFilter.DateFrom != null)
        {
            query = query.Where(r => r.StartDate >= mainListFilter.DateFrom);
        }
        if (mainListFilter.DateTo != null)
        {
            query = query.Where(r => r.StartDate <= mainListFilter.DateTo);
        }
        if (mainListFilter.StartPlace != null)
        {
            query = query.Where(r => r.StartPlace != null && r.StartPlace.Id == mainListFilter.StartPlace);
        }
        if (mainListFilter.EndPlace != null)
        {
            query = query.Where(r => r.EndPlace != null && r.EndPlace.Id == mainListFilter.EndPlace);
        }

        query = query
            .AsNoTracking()
            .Where(r => r.StartDate > DateTime.UtcNow
                        && r.FreeSeats - r.Participants.Count > 0);
            
        
        if (mainListFilter is { PageNumber: not null, PageSize: not null })
        {
            query = query
                .OrderBy(r => r.StartDate).Skip((mainListFilter.PageNumber.Value - 1) * (mainListFilter.PageSize.Value))
                .Take(mainListFilter.PageSize.Value + 1);
        }
        
        var requests = await query.Select(r => new RequestMainListItemWithParticipantsId
        {
            Id = r.Id,
            FreeSeats = r.FreeSeats,
            StartDate = r.StartDate,
            StartPlaceTitle = r.StartPlace != null ? r.StartPlace.Title : null,
            EndPlaceTitle = r.EndPlace != null ? r.EndPlace.Title : null,
            LeaderId = r.LeaderId,
            ParticipantsId = r.Participants
                .Select(rp => rp.UserId)
                .ToArray(),
            DriverId = r.RequestDriverCandidates
                .Where(rdc => rdc.IsChosen)
                .Select(rdc => rdc.DriverId)
                .FirstOrDefault(),
            CandidatesIds = r.RequestDriverCandidates.Select(rdc => rdc.DriverId).ToArray(),
            RequestType = r.RequestType,
            IsDriverSearchFeatureEnabled = r.IsDriverSearchFeatureEnabled,
        }).ToArrayAsync(ct);

        return requests;
    }
    
    public async Task<RequestCardWithParticipants> GetRequestCardWithParticipantsAsync( Guid id, Guid currentUserId, CancellationToken ct) 
    {
        var request = await context.Requests.Where(r => r.Id == id).Select(r => new RequestCardWithParticipants
        {
            Id = r.Id, StartDate = r.StartDate,
            StartPlaceTitle = context.Places.Where(p => p.Id == r.StartPlaceId).Select(p => p.Title).FirstOrDefault(),
            EndPlaceTitle = context.Places.Where(p => p.Id == r.EndPlaceId).Select(p => p.Title).FirstOrDefault(),
            OccupiedSeatsByParticipants = r.Participants.Where(rp => rp.CarSeat.HasValue)
                .Select(rp => rp.CarSeat!.Value).ToArray(),
            OccupiedSeatsByLeader = r.OccupiedSeatsByLeader,
            Participants = r.Participants.Select(rp => new RequestParticipantDto
            {
                Id = rp.UserId, Name = rp.User.FullName.Name, Surname = rp.User.FullName.Surname,
                VkLink = rp.User.ExternalIdentityLinks.Where(l => l.ProviderType == ProviderType.Vk).Select(l => l.Link)
                    .FirstOrDefault(),
                TgLink = rp.User.ExternalIdentityLinks.Where(l => l.ProviderType == ProviderType.Telegram)
                    .Select(l => l.Link).FirstOrDefault(),
                AvatarUrl = rp.User.Image != null ? rp.User.Image.FullPath : rp.User.ExternalAvatarUrl,
                CarSeat = rp.CarSeat,
                Rating = rp.User.PassengerRatingCount != 0
                    ? rp.User.PassengerRatingSum / (double)rp.User.PassengerRatingCount
                    : null,
                RateByCurrentUser = r.ParticipantRequestRates
                    .Where(p => p.RaterId == currentUserId && p.RatedParticipantId == rp.UserId)
                    .Select(p => p.Rating.Rating).FirstOrDefault(),
            }).ToArray(),
            Leader = context.Users.Where(u => u.Id == r.LeaderId).Select(u => new RequestParticipantDto
            {
                Id = u.Id, Name = u.FullName.Name, Surname = u.FullName.Surname,
                TgLink = u.ExternalIdentityLinks.First(up => up.ProviderType == ProviderType.Telegram).ProviderKey,
                VkLink = u.ExternalIdentityLinks.First(up => up.ProviderType == ProviderType.Vk).ProviderKey,
                AvatarUrl = u.Image != null ? u.Image.FullPath : u.ExternalAvatarUrl, CarSeat = null,
                Rating = u.PassengerRatingCount != 0 ? u.PassengerRatingSum / (double)u.PassengerRatingCount : null,
                RateByCurrentUser = r.ParticipantRequestRates
                    .Where(p => p.RaterId == currentUserId && p.RatedParticipantId == u.Id).Select(p => p.Rating.Rating)
                    .FirstOrDefault(),
            }).First(),
            FreeSeats = r.FreeSeats,
            StartCoordinate = r.StartCoordinate != null
                ? new CoordinateDto { Latitude = r.StartCoordinate.Latitude, Longitude = r.StartCoordinate.Longitude, }
                : null,
            EndCoordinate = r.EndCoordinate != null
                ? new CoordinateDto { Latitude = r.EndCoordinate.Latitude, Longitude = r.EndCoordinate.Longitude, }
                : null,
            ImagePath = r.Image == null ? null : r.Image.FullPath, RequestType = r.RequestType,
            DriverPrice = r.IsDriverSearchFeatureEnabled ? 
                r.RequestDriverCandidates
                    .Where(rdc => rdc.IsChosen)
                    .Select(rdc => rdc.Price).FirstOrDefault() : r.DriverPrice,
            DriverCandidates = r.RequestDriverCandidates.Select(c => new DriverCandidateInfo
            {
                Id = c.DriverId, Price = c.Price,
                Car = c.Driver.CarModel == null
                    ? null
                    : new CarInfo
                    {
                        Id = c.Driver.CarModel.Id, Brand = c.Driver.CarModel.Brand, Model = c.Driver.CarModel.Model,
                    },
                Rating = c.Driver.DriverRatingCount != 0
                    ? (double)c.Driver.DriverRatingSum / c.Driver.DriverRatingCount
                    : null,
                FirstName = c.Driver.FullName.Name, SecondName = c.Driver.FullName.Surname,
            }).ToArray(),
            Driver = r.RequestType == RequestType.ByDriver
                ? context.Users.Where(u => u.Id == r.LeaderId).Select(u => new DriverDto
                {
                    Id = u.Id, Name = u.FullName.Name, Surname = u.FullName.Surname,
                    TgLink = u.ExternalIdentityLinks.First(up => up.ProviderType == ProviderType.Telegram).ProviderKey,
                    VkLink = u.ExternalIdentityLinks.First(up => up.ProviderType == ProviderType.Vk).ProviderKey,
                    AvatarUrl = u.Image != null ? u.Image.FullPath : u.ExternalAvatarUrl, CarSeat = null,
                    CarModel = u.CarModel == null ? null : u.CarModel.Model,
                    CarBrand = u.CarModel == null ? null : u.CarModel.Brand,
                    Rating = u.DriverRatingCount != 0 ? u.DriverRatingSum / (double)u.DriverRatingCount : null,
                    RateByCurrentUser = r.ParticipantRequestRates
                        .Where(rp => rp.RaterId == currentUserId)
                        .Select(rp => rp.Rating.Rating).FirstOrDefault(),
                }).First()
                : context.RequestDriverCandidates.Where(c => c.RequestId == id && c.IsChosen == true).Select(c =>
                    new DriverDto
                    {
                        Id = c.Driver.Id, Name = c.Driver.FullName.Name, Surname = c.Driver.FullName.Surname,
                        TgLink = c.Driver.ExternalIdentityLinks.First(up => up.ProviderType == ProviderType.Telegram)
                            .ProviderKey,
                        VkLink = c.Driver.ExternalIdentityLinks.First(up => up.ProviderType == ProviderType.Vk)
                            .ProviderKey,
                        AvatarUrl = c.Driver.Image != null ? c.Driver.Image.FullPath : c.Driver.ExternalAvatarUrl,
                        CarSeat = null, CarModel = c.Driver.CarModel == null ? null : c.Driver.CarModel.Model,
                        CarBrand = c.Driver.CarModel == null ? null : c.Driver.CarModel.Brand,
                        Rating = c.Driver.DriverRatingCount != 0
                            ? c.Driver.DriverRatingSum / (double)c.Driver.DriverRatingCount
                            : null,
                        RateByCurrentUser = r.ParticipantRequestRates
                            .Where(rp => rp.RaterId == currentUserId)
                            .Select(rp => rp.Rating.Rating).FirstOrDefault(),
                    }).FirstOrDefault(),
            IsSeatsFeatureEnabled = r.IsSeatsFeatureEnabled,
            IsDriverSearchFeatureEnabled = r.IsDriverSearchFeatureEnabled
        })
            .AsSplitQuery()
            .FirstOrDefaultAsync(ct) ?? throw new NotFoundException(nameof(Request));
        
        return request;
    }
    
    public async Task<RequestCard> GetRequestCardAsync(Guid id, Guid? currentUserId, CancellationToken ct)
    {
        var request = await context.Requests
            .Where(r => r.Id == id)
            .Select(r => new RequestCard
            {
                Id = r.Id,
                StartDate = r.StartDate,
                StartPlaceTitle = context.Places
                    .Where(p => p.Id == r.StartPlaceId)
                    .Select(p => p.Title)
                    .First(),
                EndPlaceTitle = context.Places
                    .Where(p => p.Id == r.EndPlaceId)
                    .Select(p => p.Title)
                    .First(),
                FreeSeats = r.FreeSeats,
                OccupiedSeatsByParticipants = r.Participants
                    .Where(rp => rp.CarSeat.HasValue)
                    .Select(rp => rp.CarSeat!.Value)
                    .ToArray(),
                OccupiedSeatsByLeader = r.OccupiedSeatsByLeader,
                StartCoordinate = r.StartCoordinate != null ? new CoordinateDto
                {
                    Latitude = r.StartCoordinate.Latitude,
                    Longitude = r.StartCoordinate.Longitude,
                } : null,
                EndCoordinate = r.EndCoordinate != null ? new CoordinateDto
                {
                    Latitude = r.EndCoordinate.Latitude,
                    Longitude = r.EndCoordinate.Longitude,
                } : null,
                ImagePath = r.Image == null ? null : r.Image.StorageKey,
                RequestType = r.RequestType,
                DriverPrice = r.IsDriverSearchFeatureEnabled ? 
                    r.RequestDriverCandidates
                        .Where(rdc => rdc.IsChosen)
                        .Select(rdc => rdc.Price).FirstOrDefault() : r.DriverPrice,
                Driver = r.RequestType == RequestType.ByDriver ? context.Users
                    .Where(u => u.Id == r.LeaderId)
                    .Select(u => new DriverDto
                    {
                        Id = u.Id,
                        Name = u.FullName.Name,
                        Surname = u.FullName.Surname,
                        TgLink = u.ExternalIdentityLinks.First(up => up.ProviderType == ProviderType.Telegram).ProviderKey,
                        VkLink = u.ExternalIdentityLinks.First(up => up.ProviderType == ProviderType.Vk).ProviderKey,
                        AvatarUrl = u.Image != null ? u.Image.FullPath : u.ExternalAvatarUrl,
                        CarSeat = null,
                        CarModel = u.CarModel == null ? null : $"{u.CarModel.Brand} {u.CarModel.Model}",
                        Rating = u.DriverRatingCount != 0 ? u.DriverRatingSum/(double)u.DriverRatingCount : null,
                    })
                    .First() : context.RequestDriverCandidates
                    .AsNoTracking()
                    .Where(c => c.RequestId == id && c.IsChosen)
                    .Select(c => new DriverDto
                    {
                        Id = c.Driver.Id,
                        Name = c.Driver.FullName.Name,
                        Surname = c.Driver.FullName.Surname,
                        TgLink = c.Driver.ExternalIdentityLinks
                            .Where(up => up.ProviderType == ProviderType.Telegram)
                            .Select(up => up.ProviderKey)
                            .FirstOrDefault(),
                        VkLink = c.Driver.ExternalIdentityLinks
                            .Where(up => up.ProviderType == ProviderType.Vk)
                            .Select(up => up.ProviderKey)
                            .FirstOrDefault(),
                        AvatarUrl = c.Driver.Image != null
                            ? c.Driver.Image.FullPath
                            : c.Driver.ExternalAvatarUrl,
                        CarSeat = null,
                        CarModel = c.Driver.CarModel == null ? null : c.Driver.CarModel.Model,
                        CarBrand = c.Driver.CarModel == null ? null : c.Driver.CarModel.Brand,
                        Rating = c.Driver.DriverRatingCount != 0
                            ? c.Driver.DriverRatingSum / (double)c.Driver.DriverRatingCount
                            : null,
                        RateByCurrentUser = null
                    })
                    .FirstOrDefault(),
                IsSeatsFeatureEnabled = r.IsSeatsFeatureEnabled,
                IsDriverSearchFeatureEnabled = r.IsDriverSearchFeatureEnabled,
                DriverCandidates = r.RequestDriverCandidates.Select(c => new DriverCandidateInfo
                {
                    Rating = c.Driver.DriverRatingCount != 0 ? (double)c.Driver.DriverRatingSum / c.Driver.DriverRatingCount : null,
                    Price = c.Price,
                    Car = c.Driver.CarModel == null ? null : new CarInfo
                    {
                        Id = c.Driver.CarModel.Id,
                        Brand = c.Driver.CarModel.Brand,
                        Model = c.Driver.CarModel.Model,
                    },
                    IsMe = c.DriverId == currentUserId
                }).ToArray(),
            })
            .AsSplitQuery()
            .FirstOrDefaultAsync(ct) ?? throw new NotFoundException(nameof(Request));
        
        return request;
    }

    public async Task<bool> IsUserInRequestAsync(Guid userId, Guid requestId, CancellationToken ct)
    {
        return await context.Requests.AnyAsync(
            r => r.Id == requestId &&
                 (r.LeaderId == userId ||
                  r.Participants.Any(rp => rp.UserId == userId) ||
                  r.RequestDriverCandidates.Any(rdc => rdc.DriverId == userId && rdc.IsChosen == true)),
            ct);
    }

    public async Task<GetRequestsPaginationResult> GetUserMainListRequests(
        Guid userId,
        MyRequestsFilter myRequestsFilter,
        CancellationToken ct)
    {
        var query = context.Requests.AsQueryable();

        int? total = null;
        query = query
            .AsNoTracking()
            .OrderByDescending(r => r.StartDate)
            .Where(r => r.LeaderId == userId ||
                        r.Participants.Any(rp => rp.UserId == userId)
                        || r.RequestDriverCandidates.Any(rdc => rdc.DriverId == userId));
        
        if (myRequestsFilter is { PageNumber: not null, PageSize: not null })
        {
            total = await query.CountAsync(ct);
            query = query
                .OrderByDescending(r => r.StartDate)
                .ThenByDescending(r => r.Id)
                .Skip((myRequestsFilter.PageNumber.Value - 1) * myRequestsFilter.PageSize.Value)
                .Take(myRequestsFilter.PageSize.Value + 1);
        }
        
        if (myRequestsFilter is { Month: not null, Year: not null })
        {
            var startDate = new DateTime(myRequestsFilter.Year.Value, myRequestsFilter.Month.Value, 1).AddDays(-10);
            var endDate = startDate.AddDays(50);
            
            query = query
                .Where(r => r.StartDate >= startDate && r.StartDate <= endDate);
        }
        
        var requests = await query.Select(r => new RequestMainListItemWithParticipantsId
            {
                Id = r.Id,
                FreeSeats = r.FreeSeats,
                StartDate = r.StartDate,
                StartPlaceTitle = r.StartPlace != null ? r.StartPlace.Title : null,
                EndPlaceTitle = r.EndPlace != null ? r.EndPlace.Title : null,
                LeaderId = r.LeaderId,
                DriverId = r.RequestDriverCandidates
                    .Where(rdc => rdc.IsChosen)
                    .Select(rdc => rdc.DriverId)
                    .FirstOrDefault(),
                CandidatesIds = r.RequestDriverCandidates.Select(rdc => rdc.DriverId).ToArray(),
                ParticipantsId = r.Participants.Select(rp => rp.UserId).ToArray(),
                RequestType = r.RequestType,
                IsDriverSearchFeatureEnabled = r.IsDriverSearchFeatureEnabled,
            })
            .AsSplitQuery()
            .ToArrayAsync(ct);

        return new GetRequestsPaginationResult
        {
            Requests = requests,
            Total = total,
        };
    }

    public async Task<Guid> GetLeaderIdAsync(Guid requestId, CancellationToken ct)
    {
        return await context.Requests.Where(r => r.Id == requestId)
            .Select(r => r.LeaderId)
            .FirstOrDefaultAsync(ct);
    }
    
    public async Task<RequestRatingInfo> GetRequestRatingInfoAsync(
        Guid requestId,
        Guid userId,
        CancellationToken ct)
    {
        return await context.Requests
            .Where(r => r.Id == requestId)
            .Select(r => new RequestRatingInfo
            {
                ParticipantsWithLeaderExceptSelfCount = r.Participants.Count,
                RatesToParticipantsCount = context.ParticipantToParticipantRequestRates
                    .Count(rate => rate.RequestId == r.Id && rate.RaterId == userId),
                IsUserInRequest =
                    r.LeaderId == userId ||
                    r.Participants.Any(p => p.UserId == userId) ||
                    r.RequestDriverCandidates.Any(rdc => rdc.DriverId == userId && rdc.IsChosen),
                // + 1 считаем лидера
                ParticipantsCount = r.Participants.Count + r.RequestDriverCandidates.Count(rdc => rdc.IsChosen) + 1,
            })
            .FirstOrDefaultAsync(ct) ?? throw new NotFoundException(nameof(Request));
    }

    public async Task<bool> IsUserInCandidatesAsync(Guid requestId, Guid userId, CancellationToken ct)
    {
        return await context.RequestDriverCandidates
            .AnyAsync(c => c.RequestId == requestId && c.DriverId == userId, ct);
    }
}