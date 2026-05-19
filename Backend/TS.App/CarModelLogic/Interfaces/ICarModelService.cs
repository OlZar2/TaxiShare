using TS.App.CarModelLogic.DTOs;

namespace TS.App.CarModelLogic.Interfaces;

public interface ICarModelService
{
    Task<CarModelSuggestion[]> GetSuggestions(string searchString, CancellationToken ct);
}