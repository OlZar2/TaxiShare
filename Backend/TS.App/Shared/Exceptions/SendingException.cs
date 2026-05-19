namespace TS.App.Shared.Exceptions;

public class SendingException(string message, Exception inner) : Exception(message, inner) { }