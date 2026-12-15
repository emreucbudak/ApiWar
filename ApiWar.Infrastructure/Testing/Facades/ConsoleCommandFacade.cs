using ApiWar.Application.Testing.Facades;

namespace ApiWar.Infrastructure.Testing.Facades;

public sealed class ConsoleCommandFacade : ITestFacade
{
    public Task<string> ExecuteAsync(string command, string parameter)
    {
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

    public string Help()
    {
        return """
            ApiWar - Yardım Menüsü

            /yardim           Yardım menüsünü görüntüler.
            /nasilkullanilir  Komutları ve kullanım örneklerini gösterir.
            /neyapar          ApiWar'ın ne işe yaradığını açıklar.

            Detaylı kullanım bilgisi için /nasilkullanilir yazabilirsiniz.
            """;
    }

    public string HowToUse()
    {
        return """
            Komutlar

            /yardim         Yardım menüsünü görüntüler.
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
