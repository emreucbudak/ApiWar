namespace ApiWar.Application.Exceptions;

public sealed class InvalidUrlException(string url)
    : Exception($"Geçersiz URL: '{url}'. Adres http:// veya https:// ile başlayan tam bir adres olmalıdır.");
