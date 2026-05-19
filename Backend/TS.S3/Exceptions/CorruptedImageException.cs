using TS.Domain.Shared.Errors;
using TS.Domain.Shared.Exceptions;

namespace TS.S3.Exceptions;

public class CorruptedImageException(Exception? innerException = null) : 
    ErrorException(IssueCodes.File.Corrupted, innerException: innerException) { }