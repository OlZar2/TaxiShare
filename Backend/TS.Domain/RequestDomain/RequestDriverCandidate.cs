using TS.Domain.Shared.Abstractions;
using TS.Domain.UserDomain;

namespace TS.Domain.RequestDomain;

public class RequestDriverCandidate : Entity
{
    public Guid RequestId { get; private set; }
    public Request Request { get; private set; }
    
    public Guid DriverId { get; private set; }
    public User Driver { get; private set; }
    
    public int Price { get; private set; }
    
    public bool IsChosen { get; private set; } = false;

    private RequestDriverCandidate(
        Request request,
        User driver,
        int price,
        Guid? id = null) : base(id ?? Guid.NewGuid())
    {
        Request = request;
        RequestId = request.Id;
        Driver = driver;
        DriverId = driver.Id;
        Price = price;
    }

    public static RequestDriverCandidate Create(Request request, User driver, int price, Guid? id = null)
    {
        return new RequestDriverCandidate(request, driver, price, id);
    }

    public void ChangePrice(int newPrice)
    {
        Price = newPrice;
    }

    public void Chose()
    {
        IsChosen = true;
    }
    
    // EF
    private RequestDriverCandidate(){}
}