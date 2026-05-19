using TS.Domain.Shared.Errors;
using TS.Domain.Shared.Exceptions;

namespace TS.Domain.RequestDomain.Exceptions;

public class JoinedInOtherRoleException() : ErrorException(IssueCodes.Request.JoinedInOtherRole) { }