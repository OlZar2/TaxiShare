using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TS.API.Controllers.Request.RequestModels;
using TS.API.Services.ClaimLogic.Interfaces;
using TS.App.RequestLogic.DTOs;
using TS.App.RequestLogic.Interfaces;
using TS.App.Shared.DTOs;

namespace TS.API.Controllers.Request;

[ApiController]
[Route("api/request")]
public class RequestController(IRequestService requestService, IClaimService claimService) : ControllerBase
{
    [HttpPost("{requestId:Guid}/join")]
    [Authorize]
    public async Task Join(Guid requestId, [FromBody] JoinRequestRM joinData, CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);
        await requestService.JoinRequestAsync(userId, requestId, joinData.CarSeat, ct);
    }
    
    [HttpPost]
    [Authorize]
    public async Task Create([FromBody] CreateRequestRM request, CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);

        var createRequestData = new CreateRequestData
        {
            UserId = userId,
            FreeSeats = request.FreeSeats,
            StartDate = request.StartDate,
            StartPlaceId = request.StartPlaceId,
            EndPlaceId = request.EndPlaceId,
            StartCoordinates = request.StartCoordinates,
            EndCoordinates = request.EndCoordinates,
            ImageId = request.ImageId,
            OccupiedSeats = request.OccupiedSeats,
            RequestType = request.RequestType,
            DriverPrice = request.DriverPrice,
            IsSeatsFeatureEnabled = request.IsSeatsFeatureEnabled,
            IsDriverSearchFeatureEnabled = request.IsDriverSearchFeatureEnabled
        };
        
        await requestService.CreateRequestAsync(createRequestData, ct);
    }

    [HttpPost("{requestId:Guid}/remove/{participantId:Guid}")]
    [Authorize]
    public async Task DeleteParticipant(Guid requestId, Guid participantId, CancellationToken ct)
    {
        var currentUserId = claimService.GetUserGuid(HttpContext.User);

        var deleteData = new DeleteParticipantData
        {
            CurrentUserId = currentUserId,
            RequestId = requestId,
            ParticipantId = participantId,
        };
        
        await requestService.DeleteParticipantAsync(deleteData, ct);
    }

    [HttpGet]
    public async Task<RequestMainListItemWithParticipantsId[]> GetForMainList(
        [FromQuery] GetMainListRM? requestModel,
        CancellationToken ct)
    {
        var mainListFilter = new MainListFilter(
            DateFrom: requestModel?.DateFrom,
            DateTo: requestModel?.DateTo,
            StartPlace: requestModel?.StartPlace,
            EndPlace: requestModel?.EndPlace,
            PageSize: requestModel?.PageSize,
            PageNumber: requestModel?.PageNumber);
        
        return await requestService.GetForMainListWithParticipantsId(mainListFilter, ct);
    }
    
    [Authorize]
    [HttpGet("{requestId:Guid}/with-participants/")]
    public async Task<RequestCardWithParticipants> GetRequestCardWithParticipants(Guid requestId, CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);
        return await requestService.GetRequestCardWithParticipants(userId, requestId, ct);
    }

    [HttpGet("{id:Guid}")]
    public async Task<RequestCard> GetRequestCard(Guid id, CancellationToken ct)
    {
        var userId = claimService.GetNullableUserGuid(HttpContext.User);
        return await requestService.GetRequestCard(id, userId, ct);
    }

    [Authorize]
    [HttpGet("{requestId:Guid}/is-in-request")]
    public async Task<bool> IsInRequestAsync(Guid requestId, CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);
        return await requestService.IsUserInRequestAsync(userId, requestId, ct);
    }
    
    [Authorize]
    [HttpGet("my-requests")]
    public async Task<GetRequestsPaginationResult> GetMyRequests(
        [FromQuery] GetMyRequestsRM? requestModel,
        CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);

        var myRequestsFilter = new MyRequestsFilter(
            PageSize: requestModel?.PageSize,
            PageNumber: requestModel?.PageNumber,
            Month: requestModel?.Month,
            Year:  requestModel?.Year);
        
        return await requestService.GetUserMainListRequests(userId, myRequestsFilter, ct);
    }
    
    [Authorize]
    [HttpPost("{requestId:guid}/rate-participant/{participantId:Guid}")]
    public async Task RateParticipant(
        Guid requestId,
        Guid participantId,
        RateRM rateParticipantRequest,
        CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);

        var rateParticipantData = new RateParticipantData
        {
            CurrentUserid = userId,
            RequestId = requestId,
            ParticipantId = participantId,
            Rate = rateParticipantRequest.Rate,
            Comment = rateParticipantRequest.Comment,
        };
        
        await requestService.RateParticipantAsync(rateParticipantData, ct);
    }
    
    [Authorize]
    [HttpPost("{requestId:guid}/join-as-candidate")]
    public async Task JoinAsCandidate(
        Guid requestId,
        JoinAsCandidateRM requestModel,
        CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);
        
        var joinAsCandidateDto = new CandidateJoinDto
        {
            Price = requestModel.Price,
            RequestId = requestId,
            UserId = userId,
        };
        
        await requestService.JoinAsCandidateAsync(joinAsCandidateDto, ct);
    }
    
    [Authorize]
    [HttpPost("{requestId:guid}/chose-candidate/{candidateId:Guid}")]
    public async Task ChoseCandidate(
        Guid requestId,
        Guid candidateId,
        CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);
        
        var chooseCandidateDto = new ChooseCandidateDto
        {
            CandidateId = candidateId,
            RequestId = requestId,
            CurrentUserId = userId,
        };
        
        await requestService.ChoseCandidateAsDriver(chooseCandidateDto, ct);
    }
    
    [Authorize]
    [HttpDelete("{requestId:guid}/candidate/{candidateId:Guid}")]
    public async Task LeaveAsCandidate(
        Guid requestId,
        Guid candidateId,
        CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);
        
        var leaveCandidateDto = new DeleteCandidateDto
        {
            CurrentUserId = userId,
            DeletingCandidateId = candidateId,
            RequestId = requestId,
        };
        
        await requestService.DeleteCandidate(leaveCandidateDto, ct);
    }
    
    [Authorize]
    [HttpGet("{requestId:guid}/is-in-candidates")]
    public async Task<bool> IsInCandidatesAsync(
        Guid requestId,
        CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);
        
        return await requestService.IsInCandidatesAsync(requestId, userId, ct);
    }
}