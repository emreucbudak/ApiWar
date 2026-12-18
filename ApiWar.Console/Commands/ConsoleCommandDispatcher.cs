using ApiWar.Application.Commands;

namespace ApiWar.Console.Commands;

public sealed class ConsoleCommandDispatcher : IConsoleCommandDispatcher
{
    public string Dispatch(string command, string parameter)
    {
        if (!string.IsNullOrWhiteSpace(parameter))
            return "Bu komut parametre kabul etmiyor.";

        return command switch
        {
            "yardim" => Help(),
            "nasilkullanilir" => HowToUse(),
            "neyapar" => WhatDoesItDo(),
            _ => throw new ArgumentException("Invalid console command.", nameof(command)),
        };
    }

    private static string Help()
    {
        return """
            ApiWar - Yardım Menüsü

            /yardim           Yardım menüsünü görüntüler.
            /nasilkullanilir  Komutları ve kullanım örneklerini gösterir.
            /neyapar          ApiWar'ın ne işe yaradığını açıklar.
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
            /proxyyukle <dosya yolu>  Her satırında bir kayıt olan metin dosyasını yükler.
            /proxytemizle             Listeyi bellekten kaldırır. Kaynak dosyayı korur.
            /api <seçenek>  API testini seçer.
            /web <seçenek>  Web sitesi testini seçer.

            Komut ile seçenek arasına bir boşluk koyun.
            Örneğin, girdi testini seçmek için /web input yazın.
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
