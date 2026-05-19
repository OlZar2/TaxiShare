using TS.Domain.Shared.Errors;
using TS.Domain.Shared.Exceptions;

namespace TS.App.Shared.Exceptions;

public class ConcurrentRequestException(string? message) : 
    ErrorException(IssueCodes.Application.ConcurrentRequest, message) { }