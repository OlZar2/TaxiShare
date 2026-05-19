using TS.Domain.Shared.Errors;

namespace TS.Domain.Shared.Exceptions;

public class TooSmallException(string field) : ErrorException(IssueCodes.TooSmall, field) { }