using Microsoft.EntityFrameworkCore;
using TS.App.CarModelLogic.DTOs;
using TS.App.Interfaces.QueryServices;
using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain;
using TS.Persistence.Context;

namespace TS.Persistence.QueryServices;

public class EFCarModelQueryService(ApplicationDbContext context) : ICarModelQueryService
{
    public async Task<CarModelSuggestion[]> GetSuggestions(string searchString, CancellationToken ct)
    {
        var terms = searchString
            .Trim()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var fullTextQuery = string.Join(" AND ", terms.Select(t => $"\"{t}*\""));

        return await context.CarModels
            .Where(cm =>
                EF.Functions.Contains(cm.SearchText, fullTextQuery) ||
                EF.Functions.Contains(cm.SearchTextRus, fullTextQuery))
            .Select(cm => new CarModelSuggestion(cm.Id, cm.Model, cm.Brand))
            .Take(10)
            .ToArrayAsync(ct);
    }

    public async Task<CarModel> GetById(Guid id, CancellationToken ct)
    {
        var carModel = await context.CarModels.FirstOrDefaultAsync(cm => cm.Id == id, ct)
            ?? throw new NotFoundException(nameof(CarModel));

        return carModel;
    }
}