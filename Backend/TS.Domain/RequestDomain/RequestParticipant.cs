using TS.Domain.RequestDomain.Enums;
using TS.Domain.UserDomain;

namespace TS.Domain.RequestDomain;

public class RequestParticipant
{
    public Guid RequestId { get; private set; }
    public Request Request { get; private set; }
    public Guid UserId { get; private set; }
    public User User { get; private set; }
    public CarSeat? CarSeat { get; private set; }

    private RequestParticipant(Request request, User user, CarSeat? carSeat)
    {
        Request = request;
        User = user;
        RequestId = request.Id;
        UserId = user.Id;
        CarSeat = carSeat;
    }

    public static RequestParticipant Create(Request request, User user, CarSeat? carSeat)
    {
        return new RequestParticipant(request, user, carSeat);
    }
    
    // EF
    private RequestParticipant() {}
}