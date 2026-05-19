using TS.Domain.Shared.Errors;

namespace TS.Domain.Shared.Exceptions;

public class TooLongException(string field, string? message = null) : ErrorException(IssueCodes.TooLong, field, message) { }