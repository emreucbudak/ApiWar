namespace ApiWar.Application.Exceptions;

public sealed class MissingQueryParameterException(string url)
    : Exception($"Adreste parametre yok: '{url}'. Örnek: https://example.com/urunler?id=5");
