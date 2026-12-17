using ApiWar.Application.Commands;
using ApiWar.Application.Contexts;
using ProxyModel = ApiWar.Domain.Models.Proxy;

namespace ApiWar.Infrastructure.Commands;

public sealed class ProxyCommandDispatcher : IProxyCommandDispatcher
{
    public Task<string> DispatchAsync(string command, string parameter)
    {
        return command switch
        {
            "proxyyukle" => LoadProxiesAsync(parameter),
            "proxytemizle" => Task.FromResult(ClearProxies(parameter)),
            _ => throw new ArgumentException("Invalid proxy command.", nameof(command)),
        };
    }

    private static string ClearProxies(string parameter)
    {
        if (!string.IsNullOrWhiteSpace(parameter))
            return "Bu komut parametre kabul etmiyor.";

        ProxyContext.ClearProxies();
        return "Proxy listesi temizlendi.";
    }

    private static async Task<string> LoadProxiesAsync(string parameter)
    {
        var path = parameter.Trim().Trim('"');
        if (string.IsNullOrWhiteSpace(path))
            return "Kullanım: /proxyyukle <dosya yolu>";

        if (ProxyContext.Proxies.Count > 0)
            return "Proxy listesi zaten yüklendi.";

        var proxies = new List<ProxyModel>();
        try
        {
            path = Path.GetFullPath(path);
            if (path.StartsWith(@"\\") || new DriveInfo(Path.GetPathRoot(path)!).DriveType == DriveType.Network)
                return "Yerel bir dosya seçin.";

            await foreach (var line in File.ReadLinesAsync(path))
            {
                var address = line.Trim();
                if (address.Length > 0)
                    proxies.Add(new ProxyModel { Address = address });
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return "Dosya okunamadı. Dosya yolunu ve erişim izinlerini kontrol edin.";
        }

        if (proxies.Count == 0)
            return "Dosyada proxy kaydı bulunamadı.";

        ProxyContext.LoadProxies(proxies);
        return $"{proxies.Count} proxy kaydı yüklendi.";
    }
}
