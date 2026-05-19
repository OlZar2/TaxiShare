using TS.App.CarModelLogic.DTOs;
using TS.Domain.UserDomain;

namespace TS.App.Interfaces.QueryServices;

public interface ICarModelQueryService
{
    Task<CarModelSuggestion[]> GetSuggestions(string searchString, CancellationToken ct);
    Task<CarModel> GetById(Guid id, CancellationToken ct);
}