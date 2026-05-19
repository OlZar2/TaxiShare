using TS.Domain.Shared.Abstractions;

namespace TS.Domain.UserDomain;

public class CarModel : Entity
{
    public string Brand { get; private set; }
    public string BrandRus { get; private set; }
    public string Model { get; private set; }
    public string ModelRus { get; private set; }
    
    public string SearchText { get; private set; }
    public string SearchTextRus { get; private set; }
}