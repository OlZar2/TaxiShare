using TS.Domain.Shared.Errors;
using TS.Domain.Shared.Exceptions;

namespace TS.S3.Exceptions;

public class ForbiddenFormatException() : ErrorException(IssueCodes.File.ForbiddenFormat) { }