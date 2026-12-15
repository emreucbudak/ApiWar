using ApiWar.Application.Contexts;
using ApiWar.Application.Proxy;
using ProxyModel = ApiWar.Domain.Models.Proxy;

namespace ApiWar.Infrastructure.Proxy;

public sealed class ProxyRotatorService : IProxyRotatorService
{
    private long _index = -1;

    public ProxyModel? GetNextProxy()
    {
        var proxies = ProxyContext.Proxies;
        if (proxies.Count == 0)
            return null;

        var index = unchecked((ulong)Interlocked.Increment(ref _index));
        return proxies[(int)(index % (ulong)proxies.Count)];
    }
}
