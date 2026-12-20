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

        await task;
        return string.Empty;
    }

    public async Task LoginAsync(string address)
    {
        try
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();
            var page = await browser.NewPageAsync();
            await page.GotoAsync(address);
        }
        catch
        {
            throw;
        }
    }

    public async Task InputAsync(string address)
    {
        try
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();
            var page = await browser.NewPageAsync();
            await page.GotoAsync(address);
        }
        catch
        {
            throw;
        }
    }

    public async Task SessionAsync()
    {
        try
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();
        }
        catch
        {
            throw;
        }
    }

    public async Task LogoutAsync()
    {
        try
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();
        }
        catch
        {
            throw;
        }
    }

    public async Task SqlInjectionUrlAsync(string url)
    {
        try
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();
        }
        catch
        {
            throw;
        }
    }

    public async Task SqlInjectionFormAsync(string url)
    {
        try
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();
        }
        catch
        {
            throw;
        }
    }
}
