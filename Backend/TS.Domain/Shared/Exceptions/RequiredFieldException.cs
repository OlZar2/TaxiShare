using TS.Domain.Shared.Errors;

namespace TS.Domain.Shared.Exceptions;

public class RequiredFieldException(string field) : ErrorException(IssueCodes.Required, field) { }