using ApiWar.Application.Commands;
using ApiWar.Application.Contexts;

namespace ApiWar.Console.Commands;

public sealed class ConsoleCommandDispatcher : IConsoleCommandDispatcher
{
    public string Dispatch(string command, string parameter)
    {
        return command switch
        {
            "dosyayolu" => SetFilePath(parameter),
            _ when !string.IsNullOrWhiteSpace(parameter) => "Bu komut parametre kabul etmiyor.",
            "yardim" => Help(),
            "nasilkullanilir" => HowToUse(),
            "neyapar" => WhatDoesItDo(),
            _ => throw new ArgumentException("Invalid console command.", nameof(command)),
        };
    }

    private static string SetFilePath(string parameter)
    {
        var filePath = parameter.Trim().Trim('"');
        if (string.IsNullOrWhiteSpace(filePath) || Path.EndsInDirectorySeparator(filePath) || Directory.Exists(filePath))
            return "Kullanım: /dosyayolu <dosya yolu>  Örnek: /dosyayolu rapor.txt";

        if (!filePath.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            filePath += ".txt";

        ConsoleContext.FilePath = filePath;
        return $"Dosya yolu ayarlandı: {filePath}";
    }

    private static string Help()
    {
        return """
            ApiWar - Yardım Menüsü

            /yardim           Yardım menüsünü görüntüler.
            /nasilkullanilir  Komutları ve kullanım örneklerini gösterir.
            /neyapar          ApiWar'ın ne işe yaradığını açıklar.
            /dosyayolu        Bu oturum için dosya yolunu ayarlar.
            /proxyyukle       Yerel dosyadan proxy listesini yükler.
            /proxytemizle     Bellekteki proxy listesini temizler.

            Detaylı kullanım bilgisi için /nasilkullanilir yazabilirsiniz.
            """;
    }

    private static string HowToUse()
    {
        return """
            Komutlar

            /yardim         Yardım menüsünü görüntüler.
            /dosyayolu <dosya yolu>   Raporların ekleneceği TXT dosyasını belirler.
            /proxyyukle <dosya yolu>  Her satırında bir kayıt olan metin dosyasını yükler.
            /proxytemizle             Listeyi bellekten kaldırır. Kaynak dosyayı korur.

            API testleri

            /api endpoint <url> <metot>            Örnek: /api endpoint https://example.com GET
            /api authentication <giriş-url> <yetki-url>
            /api load <url> <istek-sayısı>
            /api rate limit <url> <istemci-sayısı>

            Web testleri

            /web login <url>
            /web input <url>
            /web session
            /web logout
            /web sql injection url <url>
            /web sql injection form <url>

            Komut ile seçenek arasına bir boşluk koyun.
            Örneğin, girdi testini çalıştırmak için /web input https://example.com yazın.
            """;
    }

    private static string WhatDoesItDo()
    {
        return """
            ApiWar, web siteleri ve API'ler için geliştirilen bir konsol aracıdır.
            Amacı, izinli testlerde web sitelerinin kullanıcı girdilerini nasıl
            işlediğini ve API'lerin isteklere nasıl yanıt verdiğini incelemektir.
            """;
    }
}
