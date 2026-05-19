using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TS.API.Services.ClaimLogic.Interfaces;
using TS.App.PlaceLogic.DTOs;
using TS.App.PlaceLogic.Interfaces;
using TS.App.Shared.DTOs;

namespace TS.API.Controllers.Place;

[ApiController]
[Route("api/place")]
public class PlaceController(IPlaceService placeService, IClaimService claimService) : ControllerBase
{
    [HttpGet("select-list")]
    public async Task<SimpleItem[]> GetForSelect(CancellationToken ct) =>
        await placeService.GetSimplePlacesAsync(ct);

    [HttpPost]
    [Authorize]
    public async Task UpdatePlacesAsync(UpdatePlaceData[] updateData, CancellationToken ct)
    {
        var userId = claimService.GetUserGuid(HttpContext.User);
        await placeService.UpdatePlacesAsync(updateData, userId, ct);
    }
    
    [HttpGet]
    public async Task<PlaceOnMap[]> GetForMap(CancellationToken ct) =>
        await placeService.GetPlacesOnMapAsync(ct);
}