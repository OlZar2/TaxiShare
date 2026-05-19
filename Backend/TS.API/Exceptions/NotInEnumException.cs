using TS.Domain.Shared.Errors;
using TS.Domain.Shared.Exceptions;

namespace TS.API.Exceptions;

public class NotInEnumException(string field) : ErrorException(IssueCodes.InvalidValue, field) { }