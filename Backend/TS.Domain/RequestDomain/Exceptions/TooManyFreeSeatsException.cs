using TS.Domain.Shared.Errors;
using TS.Domain.Shared.Exceptions;

namespace TS.Domain.RequestDomain.Exceptions;

public class TooManyFreeSeatsException() : ErrorException(IssueCodes.TooSmall)
{
    
}