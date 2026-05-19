using TS.Domain.Shared.Errors;
using TS.Domain.Shared.Exceptions;

namespace TS.Domain.RequestDomain.Exceptions;

public class WrongOccupiedSeatsCountException() : ErrorException(IssueCodes.Request.WrongOccupiedSeatsCount) { }