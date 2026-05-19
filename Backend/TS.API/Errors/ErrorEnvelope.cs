namespace TS.API.Errors;

public record ErrorEnvelope(string code, string? field, string? message);