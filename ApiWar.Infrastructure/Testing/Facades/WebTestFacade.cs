using ApiWar.Application.Contexts;
using ApiWar.Application.Dtos;
using ApiWar.Application.Exceptions;
using ApiWar.Application.Helpers;
using ApiWar.Application.Reporting;
using ApiWar.Application.Testing.Facades;
using ApiWar.Application.Testing.Services;
using ApiWar.Infrastructure.Testing.Services;
using Microsoft.Playwright;

namespace ApiWar.Infrastructure.Testing.Facades;

public sealed class WebTestFacade(ISqlInjectionUrlService sqlInjectionUrlService, IDocsWriter docsWriter) : ITestFacade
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
            WebContext.Token = null;
            var report = await JwtSession.AuthenticateAsync(address);
            var dto = new LoginResponseDto
            {
                Address = report.AuthenticationEndpoint,
                IsPageLoaded = report.AuthenticationStatusCode > 0,
                IsLoginSuccessful = WebContext.Token is not null,
                ResponseTimeMs = report.ResponseTimeMs,
                ErrorMessage = report switch
                {
                    { AuthenticationStatusCode: < 200 or >= 300 } => $"Giriş isteği HTTP {report.AuthenticationStatusCode} döndürdü.",
                    { AuthorizationStatusCode: null } => "Geçerli ve süresi dolmamış bir JWT alınamadı.",
                    { IsAuthorized: true } => null,
                    _ => $"Oturum doğrulanamadı (HTTP {report.AuthorizationStatusCode})."
                }
            };
            return await docsWriter.WriteReport(LoginResponseDtoHelper.PrepareString(dto));
        }
        catch (Exception ex)
        {
            return JwtSession.DescribeError(ex);
        }
    }

    public async Task<string> InputAsync(string[] args)
    {
        var button = args is [.., "--button", var selector] ? selector : null;
        var fields = args.Skip(1).TakeWhile(arg => arg != "--button").Chunk(2).ToList();
        if (fields.Count == 0 || fields[^1].Length != 2 || (button is null && args.Contains("--button")))
            return "Kullanım: /input <url> <belirteç> <değer> [--button <buton belirteci>]";

        try
        {
            var address = args[0];
            if (!Uri.TryCreate(address, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
                throw new InvalidUrlException(address);

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();
            var page = await browser.NewPageAsync();
            await page.GotoAsync(address);

            var results = new List<InputFieldResultDto>();
            foreach (var field in fields)
                results.Add(await FillFieldAsync(page, field[0], field[1]));

            var dto = new InputResponseDto { Address = address, Fields = results };

            if (results.All(result => result.IsFound))
            {
                if (button is null)
                    await page.Locator(fields[^1][0]).First.PressAsync("Enter");
                else
                    await page.Locator(button).First.ClickAsync();

                await Task.Delay(2000);
                await page.WaitForLoadStateAsync();

                var errors = await page.Locator("[role='alert'], [class*='error' i], .text-danger")
                    .Filter(new() { Visible = true })
                    .AllInnerTextsAsync();

                dto = dto with { FinalUrl = page.Url, ErrorMessage = errors.FirstOrDefault(text => text.Any(char.IsLetter)) };
            }

            var dtoString = InputResponseDtoHelper.PrepareString(dto);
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
            if (WebContext.Token is not { } token || JwtSession.Find(token) is not { } session)
                return "Oturum bulunamadı. Önce /login ile giriş yapın.";

            var dto = await session.CheckAsync(token);
            if (!dto.IsSessionActive && ReferenceEquals(WebContext.Token, token))
                WebContext.Token = null;

            return await docsWriter.WriteReport(SessionResponseDtoHelper.PrepareString(dto));
        }
        catch (Exception ex)
        {
            return JwtSession.DescribeError(ex);
        }
    }

    public async Task<string> LogoutAsync(string[] args)
    {
        if (args.Length > 0)
            return "Kullanım: /logout";

        try
        {
            if (WebContext.Token is not { } token || JwtSession.Find(token) is not { } session)
                return "Sonlandırılacak oturum bulunamadı.";

            WebContext.Token = null;
            var dto = await session.LogoutAsync(token);

            return await docsWriter.WriteReport(LogoutResponseDtoHelper.PrepareString(dto));
        }
        catch (Exception ex)
        {
            return JwtSession.DescribeError(ex);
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

            var preparedUrl = sqlInjectionUrlService.CheckAndPrepare(url);

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();
            var page = await browser.NewPageAsync();
            var currentPage = await page.GotoAsync(url);
            var pageWithParameter = await page.GotoAsync(preparedUrl);
            var dto = new SqlInjectionUrlResponseDto()
            {
                TestName = "SQL Injection URL Testi",
                OriginalUrl = url,
                PreparedUrl = preparedUrl,
                IsCompleted = true,
                ErrorMessage = pageWithParameter?.Status is not null && pageWithParameter.Status >= 400 || currentPage == pageWithParameter
                    ? "SQL Injection olabileceğini gösteren bulgular bulundu!"
                    : "SQL Injection olabileceğini gösteren bulgular bulunamadı ama Blind SQL Injection hala olabilir!",
                
                


            };
            var dtoString = SqlInjectionUrlResponseDtoHelper.PrepareString(dto);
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

    private static async Task<InputFieldResultDto> FillFieldAsync(IPage page, string selector, string value)
    {
        var result = new InputFieldResultDto { Selector = selector, Value = value };
        try
        {
            var field = page.Locator(selector).First;
            await field.FillAsync(value, new() { Timeout = 5000 });
            var message = await field.EvaluateAsync<string?>("element => element.validationMessage");

            return result with { IsFound = true, IsValid = string.IsNullOrEmpty(message), ValidationMessage = message };
        }
        catch (Exception)
        {
            return result;
        }
    }
}
