namespace ApiWar.Application.Exceptions;

public sealed class RequestTimeoutException(string url)
    : Exception($"Site istenen sürede cevap vermedi: {url}");
