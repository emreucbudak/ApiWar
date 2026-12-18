namespace ApiWar.Application.Proxy;

public interface IProxyCommandService
{
    Task<string> LoadProxiesAsync(string parameter);
    string ClearProxies();
}
