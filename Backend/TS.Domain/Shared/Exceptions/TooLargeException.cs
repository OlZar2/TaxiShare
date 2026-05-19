using TS.Domain.Shared.Errors;

namespace TS.Domain.Shared.Exceptions;

public class TooLargeException(string field) : ErrorException(IssueCodes.TooLarge, field) { }