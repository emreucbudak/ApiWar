using ApiWar.Application.Commands;
using ApiWar.Application.Proxy;
using ApiWar.Application.Testing.Factories;

namespace ApiWar.Infrastructure.Commands;

public sealed class CommandRouter(
    ITestFacadeFactory factory,
    IConsoleCommandDispatcher consoleDispatcher,
    IProxyCommandService proxyCommandService) : ICommandRouter
{
    private static readonly Dictionary<string, string> CommandRoutes = new()
    {
        ["yardim"] = "console",
        ["nasilkullanilir"] = "console",
        ["neyapar"] = "console",
        ["dosyayolu"] = "console",
        ["proxyyukle"] = "proxyyukle",
        ["proxytemizle"] = "proxytemizle",
        ["endpoint"] = "api",
        ["authentication"] = "api",
        ["load"] = "api",
        ["ratelimit"] = "api",
        ["login"] = "web",
        ["input"] = "web",
        ["session"] = "web",
        ["logout"] = "web",
        ["sqlurl"] = "web",
        ["sqlform"] = "web",
    };

    public async Task<string> RouteAsync(string input)
    {
        var text = input?.Trim();
        if (string.IsNullOrEmpty(text) || !text.StartsWith('/'))
            return "Geçersiz giriş. Komutlar / ile başlamalıdır.";

        var parts = text[1..].Split(' ', 2, StringSplitOptions.TrimEntries);
        var command = parts[0].ToLowerInvariant();
        var parameter = parts.Length > 1 ? parts[1] : string.Empty;

        if (!CommandRoutes.TryGetValue(command, out var route))
            return "Geçersiz komut. Komutları görmek için /yardim yazın.";

        return route switch
        {
            "console" => consoleDispatcher.Dispatch(command, parameter),
            "proxyyukle" => await proxyCommandService.LoadProxiesAsync(parameter),
            "proxytemizle" => proxyCommandService.ClearProxies(),
            _ => await factory.Create(route).ExecuteAsync(command, parameter),
        };
    }
}
