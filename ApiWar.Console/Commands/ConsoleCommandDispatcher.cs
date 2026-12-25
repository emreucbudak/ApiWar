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
        if (string.IsNullOrWhiteSpace(filePath))
            return @"Kullanım: /dosyayolu <klasör yolu>  Örnek: /dosyayolu C:\raporlar";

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
            /dosyayolu <klasör yolu>  Her test için yeni TXT raporu açılacak klasörü belirler.
            /proxyyukle <dosya yolu>  Her satırında bir kayıt olan metin dosyasını yükler.
            /proxytemizle             Listeyi bellekten kaldırır. Kaynak dosyayı korur.

            API testleri

            /endpoint <url> <metot>  Örnek: /endpoint https://example.com GET
            /authentication <giriş-url> <yetki-url>
            /load <url> <istek-sayısı>
            /ratelimit <url> <istemci-sayısı>

            Web testleri

            /login <url>
            /input <url> <belirteç> <değer> [--button <buton belirteci>]  Birden fazla belirteç ve değer yazılabilir.
            /session
            /logout
            /sqlurl <url>
            /sqlform <url>

            JWT oturumu

            /login ve /authentication için test hesabının JSON verisini APIWAR_LOGIN_JSON ile tanımlayın.
            Giriş adresi APIWAR_LOGIN_URL, korumalı kaynak adresi APIWAR_SESSION_URL ile eşleşmelidir.
            /login için ayrıca aynı uygulamanın POST çıkış adresini APIWAR_LOGOUT_URL ile tanımlayın.
            /session ve /logout son başarılı /login oturumunu kullanır.

            Komut ile parametreler arasına bir boşluk koyun.
            Örneğin, girdi testini çalıştırmak için /input https://example.com #email ali@example.com yazın.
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
