namespace ApiWar.Application.Exceptions;

public sealed class JwtTestException(string message)
    : Exception(message);
