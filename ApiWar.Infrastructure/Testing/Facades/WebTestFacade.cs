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
        if (string.IsNullOrWhiteSpace(parameter))
            return $"/{command} için bir seçenek belirtin.";

        var parts = parameter.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var task = parameter.ToLowerInvariant() switch
        {
            _ when parts is [var loginOption, var loginAddress]
                && loginOption.Equals("login", StringComparison.OrdinalIgnoreCase) => LoginAsync(loginAddress),
            _ when parts is [var option, var address]
                && option.Equals("input", StringComparison.OrdinalIgnoreCase) => InputAsync(address),
            "session" => SessionAsync(),
            "logout" => LogoutAsync(),
            _ when parts is [var sql, var injection, var target, var url]
                && sql.Equals("sql", StringComparison.OrdinalIgnoreCase)
                && injection.Equals("injection", StringComparison.OrdinalIgnoreCase) => target.ToLowerInvariant() switch
                {
                    "url" => SqlInjectionUrlAsync(url),
                    "form" => SqlInjectionFormAsync(url),
                    _ => null,
                },
            _ => null,
        };

        if (task is null)
            return "Geçersiz seçenek.";

        return await task;
    }

    public async Task<string> LoginAsync(string address)
    {
        try
        {
            if (!Uri.TryCreate(address, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
                throw new InvalidUrlException(address);

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();
            var page = await browser.NewPageAsync();
            await page.GotoAsync(address);

            var dtoString = LoginResponseDtoHelper.PrepareString(new LoginResponseDto());
            await docsWriter.WriteReport(dtoString);
            return dtoString;
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }

    public async Task<string> InputAsync(string address)
    {
        try
        {
            if (!Uri.TryCreate(address, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
                throw new InvalidUrlException(address);

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();
            var page = await browser.NewPageAsync();
            await page.GotoAsync(address);

            var dtoString = InputResponseDtoHelper.PrepareString(new InputResponseDto());
            await docsWriter.WriteReport(dtoString);
            return dtoString;
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }

    public async Task<string> SessionAsync()
    {
        try
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();

            var dtoString = SessionResponseDtoHelper.PrepareString(new SessionResponseDto());
            await docsWriter.WriteReport(dtoString);
            return dtoString;
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }

    public async Task<string> LogoutAsync()
    {
        try
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();

            var dtoString = LogoutResponseDtoHelper.PrepareString(new LogoutResponseDto());
            await docsWriter.WriteReport(dtoString);
            return dtoString;
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }

    public async Task<string> SqlInjectionUrlAsync(string url)
    {
        try
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
                throw new InvalidUrlException(url);

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();

            var dtoString = SqlInjectionUrlResponseDtoHelper.PrepareString(new SqlInjectionUrlResponseDto());
            await docsWriter.WriteReport(dtoString);
            return dtoString;
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }

    public async Task<string> SqlInjectionFormAsync(string url)
    {
        try
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
                throw new InvalidUrlException(url);

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();

            var dtoString = SqlInjectionFormResponseDtoHelper.PrepareString(new SqlInjectionFormResponseDto());
            await docsWriter.WriteReport(dtoString);
            return dtoString;
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }
}
