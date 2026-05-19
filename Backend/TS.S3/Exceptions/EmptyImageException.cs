using TS.Domain.Shared.Errors;
using TS.Domain.Shared.Exceptions;

namespace TS.S3.Exceptions;

public class EmptyImageException() : ErrorException(IssueCodes.File.Empty) { }