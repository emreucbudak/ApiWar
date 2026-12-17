using ProxyModel = ApiWar.Domain.Models.Proxy;

namespace ApiWar.Application.Contexts;

public static class ProxyContext
{
    private static IReadOnlyList<ProxyModel>? _proxies;

    public static IReadOnlyList<ProxyModel> Proxies => _proxies ?? [];

    public static void LoadProxies(List<ProxyModel> proxies)
    {
        ArgumentNullException.ThrowIfNull(proxies);

        if (_proxies is not null)
            throw new InvalidOperationException("Proxy listesi zaten yüklendi.");

        _proxies = new List<ProxyModel>(proxies).AsReadOnly();
    }

    public static void ClearProxies()
    {
        _proxies = null;
    }
}
