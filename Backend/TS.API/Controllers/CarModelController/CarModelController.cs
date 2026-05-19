using Microsoft.AspNetCore.Mvc;
using TS.App.CarModelLogic.DTOs;
using TS.App.CarModelLogic.Interfaces;

namespace TS.API.Controllers.CarModelController;

[ApiController]
[Route("api/cars")]
public class CarModelController(ICarModelService carModelService) : ControllerBase
{
    [HttpGet("suggestions/{searchString}")]
    public async Task<CarModelSuggestion[]> GetCarModelSuggestions(string searchString, CancellationToken ct)
        => await carModelService.GetSuggestions(searchString, ct);
}