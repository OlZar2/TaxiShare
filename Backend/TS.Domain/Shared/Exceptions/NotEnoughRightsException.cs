using TS.Domain.Shared.Errors;

namespace TS.Domain.Shared.Exceptions;

public class NotEnoughRightsException() : ErrorException(IssueCodes.AccessDenied) { }