using TS.App.CarModelLogic.DTOs;
using TS.App.CarModelLogic.Interfaces;
using TS.App.Interfaces.QueryServices;

namespace TS.App.CarModelLogic.Implementations;

public class CarModelService(ICarModelQueryService carModelQueryService) : ICarModelService
{
    public async Task<CarModelSuggestion[]> GetSuggestions(string searchString, CancellationToken ct) =>
        await carModelQueryService.GetSuggestions(searchString, ct);
}