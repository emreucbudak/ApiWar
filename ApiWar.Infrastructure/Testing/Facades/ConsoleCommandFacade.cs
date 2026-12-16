using ApiWar.Application.Contexts;
using ApiWar.Application.Testing.Facades;
using ProxyModel = ApiWar.Domain.Models.Proxy;

namespace ApiWar.Infrastructure.Testing.Facades;

public sealed class ConsoleCommandFacade : ITestFacade
{
    public Task<string> ExecuteAsync(string command, string parameter)
    {
        if (command == "proxyyukle")
            return LoadProxiesAsync(parameter);

        if (!string.IsNullOrWhiteSpace(parameter))
            return Task.FromResult("Bu komut parametre kabul etmiyor.");

        return Task.FromResult(command switch
        {
            "yardim" => Help(),
            "nasilkullanilir" => HowToUse(),
            "neyapar" => WhatDoesItDo(),
            _ => throw new ArgumentException("Invalid console command.", nameof(command)),
        });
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

    public string Help()
    {
        return """
            ApiWar - Yardım Menüsü

            /yardim           Yardım menüsünü görüntüler.
            /nasilkullanilir  Komutları ve kullanım örneklerini gösterir.
            /neyapar          ApiWar'ın ne işe yaradığını açıklar.
            /proxyyukle       Yerel dosyadan proxy listesini yükler.

            Detaylı kullanım bilgisi için /nasilkullanilir yazabilirsiniz.
            """;
    }

    public string HowToUse()
    {
        return """
            Komutlar

            /yardim         Yardım menüsünü görüntüler.
            /proxyyukle <dosya yolu>  Her satırında bir kayıt olan metin dosyasını yükler.
            /api <seçenek>  API testini seçer.
            /web <seçenek>  Web sitesi testini seçer.

            Komut ile seçenek arasına bir boşluk koyun.
            Örneğin, form testini seçmek için /web form yazın.
            """;
    }

    public string WhatDoesItDo()
    {
        return """
            ApiWar, web siteleri ve API'ler için geliştirilen bir konsol aracıdır.
            Amacı, izinli testlerde web formlarının kullanıcı girdilerini nasıl
            işlediğini ve API'lerin isteklere nasıl yanıt verdiğini incelemektir.
            """;
    }
}
