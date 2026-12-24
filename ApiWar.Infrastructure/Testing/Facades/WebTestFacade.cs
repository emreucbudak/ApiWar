using ApiWar.Application.Dtos;
using ApiWar.Application.Exceptions;
using ApiWar.Application.Helpers;
using ApiWar.Application.Reporting;
using ApiWar.Application.Testing.Facades;
using Microsoft.Playwright;

namespace ApiWar.Infrastructure.Testing.Facades;

public sealed class WebTestFacade(IDocsWriter docsWriter) : ITestFacade
{
    public async Task<string> ExecuteAsync(string command, string parameter)
    {
        var args = parameter.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return command switch
        {
            "login" => await LoginAsync(args),
            "input" => await InputAsync(args),
            "session" => await SessionAsync(args),
            "logout" => await LogoutAsync(args),
            "sqlurl" => await SqlInjectionUrlAsync(args),
            "sqlform" => await SqlInjectionFormAsync(args),
            _ => "Geçersiz seçenek.",
        };
    }

    public async Task<string> LoginAsync(string[] args)
    {
        if (args is not [var address])
            return "Kullanım: /login <url>";

        try
        {
            if (!Uri.TryCreate(address, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
                throw new InvalidUrlException(address);

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();
            var page = await browser.NewPageAsync();
            await page.GotoAsync(address);

            var dtoString = LoginResponseDtoHelper.PrepareString(new LoginResponseDto());
            return await docsWriter.WriteReport(dtoString);
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }

    public async Task<string> InputAsync(string[] args)
    {
        const string usage = "Kullanım: /input <url> <belirteç> <değer> --button <buton belirteci>";
        if (args is not [var address, .. var fieldArgs])
            return usage;

        string? button = null;
        if (fieldArgs is [.. var remainingArgs, "--button", var buttonSelector])
        {
            fieldArgs = remainingArgs;
            button = buttonSelector;
        }

        if (fieldArgs.Length % 2 != 0 || fieldArgs.Contains("--button"))
            return usage;

        var fields = fieldArgs.Chunk(2).Select(pair => (Selector: pair[0], Value: pair[1])).ToList();

        try
        {
            if (!Uri.TryCreate(address, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
                throw new InvalidUrlException(address);

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();
            var page = await browser.NewPageAsync();
            await page.GotoAsync(address);

            var dtoString = InputResponseDtoHelper.PrepareString(new InputResponseDto());
            return await docsWriter.WriteReport(dtoString);
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }

    public async Task<string> SessionAsync(string[] args)
    {
        if (args.Length > 0)
            return "Kullanım: /session";

        try
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();

            var dtoString = SessionResponseDtoHelper.PrepareString(new SessionResponseDto());
            return await docsWriter.WriteReport(dtoString);
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }

    public async Task<string> LogoutAsync(string[] args)
    {
        if (args.Length > 0)
            return "Kullanım: /logout";

        try
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();

            var dtoString = LogoutResponseDtoHelper.PrepareString(new LogoutResponseDto());
            return await docsWriter.WriteReport(dtoString);
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }

    public async Task<string> SqlInjectionUrlAsync(string[] args)
    {
        if (args is not [var url])
            return "Kullanım: /sqlurl <url>";

        try
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
                throw new InvalidUrlException(url);

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();

            var dtoString = SqlInjectionUrlResponseDtoHelper.PrepareString(new SqlInjectionUrlResponseDto());
            return await docsWriter.WriteReport(dtoString);
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }

    public async Task<string> SqlInjectionFormAsync(string[] args)
    {
        if (args is not [var url])
            return "Kullanım: /sqlform <url>";

        try
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
                throw new InvalidUrlException(url);

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();

            var dtoString = SqlInjectionFormResponseDtoHelper.PrepareString(new SqlInjectionFormResponseDto());
            return await docsWriter.WriteReport(dtoString);
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }
}
