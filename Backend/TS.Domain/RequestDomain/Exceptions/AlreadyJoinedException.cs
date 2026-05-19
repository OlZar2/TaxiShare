using TS.Domain.Shared.Errors;
using TS.Domain.Shared.Exceptions;

namespace TS.Domain.RequestDomain.Exceptions;

public class AlreadyJoinedException() : ErrorException(IssueCodes.Request.AlreadyJoined) { }