using TS.Domain.Shared.Errors;
using TS.Domain.Shared.Exceptions;

namespace TS.App.RequestLogic.Exceptions;

public class TooManyRequestsException() : ErrorException(IssueCodes.User.TooManyRequests) { }