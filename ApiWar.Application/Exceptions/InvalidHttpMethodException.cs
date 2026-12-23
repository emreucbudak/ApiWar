namespace ApiWar.Application.Exceptions;

public sealed class InvalidHttpMethodException(string method)
    : Exception($"Geçersiz HTTP metodu: '{method}'. Örnek: GET, POST");
