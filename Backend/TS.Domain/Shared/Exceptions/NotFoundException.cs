using TS.Domain.Shared.Errors;

namespace TS.Domain.Shared.Exceptions;

public class NotFoundException(string entity) : ErrorException(IssueCodes.NotFound, null, $"Entity {entity} not found")
{ }