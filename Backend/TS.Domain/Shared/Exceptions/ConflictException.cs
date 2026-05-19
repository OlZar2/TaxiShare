using TS.Domain.Shared.Errors;

namespace TS.Domain.Shared.Exceptions;

public class ConflictException(string message) : ErrorException(IssueCodes.Conflict, null, message) { }