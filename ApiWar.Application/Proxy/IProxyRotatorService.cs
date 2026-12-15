using ProxyModel = ApiWar.Domain.Models.Proxy;

namespace ApiWar.Application.Proxy;

public interface IProxyRotatorService
{
    ProxyModel? GetNextProxy();
}
