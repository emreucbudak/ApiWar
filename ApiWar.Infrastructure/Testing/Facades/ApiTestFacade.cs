using System.Diagnostics;
using System.Net.Http.Json;
using ApiWar.Application.Dtos;
using ApiWar.Application.Helpers;
using ApiWar.Application.Reporting;
using ApiWar.Application.Testing.Facades;
using ApiWar.Application.Testing.Services;

namespace ApiWar.Infrastructure.Testing.Facades;

public sealed class ApiTestFacade(
    ILoadCheckService loadCheckService,
    IDocsWriter docsWriter) : ITestFacade
{
    public async Task<string> ExecuteAsync(string command, string parameter)
    {
        if (string.IsNullOrWhiteSpace(parameter))
            return $"/{command} için bir seçenek belirtin.";

        var parts = parameter.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var task = parameter.ToLowerInvariant() switch
        {
            _ when parts is [var authOption, var authenticationEndpoint, var authorizationTestEndpoint]
                && authOption.Equals("authentication", StringComparison.OrdinalIgnoreCase)
                => AuthenticationAndAuthorizationAsync(authenticationEndpoint, authorizationTestEndpoint),
            _ when parts is [var load, var loadAddress, var requests]
                && load.Equals("load", StringComparison.OrdinalIgnoreCase)
                && int.TryParse(requests, out var requestCount) && requestCount > 0
                => LoadAsync(loadAddress, requestCount),
            _ when parts is [var rate, var limit, var rateLimitAddress, var count]
                && rate.Equals("rate", StringComparison.OrdinalIgnoreCase)
                && limit.Equals("limit", StringComparison.OrdinalIgnoreCase)
                && int.TryParse(count, out var clientCount) && clientCount > 0
                => RateLimitAsync(rateLimitAddress, clientCount),
            _ when parts is [var option, var address, var method]
                && option.Equals("endpoint", StringComparison.OrdinalIgnoreCase) => EndpointAsync(address, method),
            _ => null,
        };

        if (task is null)
            return "Geçersiz seçenek.";

        return await task;
    }

    public async Task<string> AuthenticationAndAuthorizationAsync(
        string authenticationEndpoint,
        string authorizationTestEndpoint,
        Dictionary<string, string>? authenticationParameters = null)
    {
        try
        {
            using var client = new HttpClient();
            using var request = new HttpRequestMessage(HttpMethod.Post, authenticationEndpoint);

            if (authenticationParameters is not null)
                request.Content = JsonContent.Create(authenticationParameters);

            using var response = await client.SendAsync(request);

            var dtoString = AuthenticationAndAuthorizationResponseDtoHelper.PrepareString(
                new AuthenticationAndAuthorizationResponseDto());
            await docsWriter.WriteReport(dtoString);
            return dtoString;
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }

    public async Task<string> LoadAsync(string address, int requestCount)
    {
        try
        {
            var dtoString = LoadResponseDtoHelper.PrepareString(new LoadResponseDto());
            await docsWriter.WriteReport(dtoString);
            return dtoString;
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }

    public async Task<string> RateLimitAsync(string address, int clientCount)
    {
        try
        {
            var dtoString = RateLimitResponseDtoHelper.PrepareString(new RateLimitResponseDto());
            await docsWriter.WriteReport(dtoString);
            return dtoString;
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }

    public async Task<string> EndpointAsync(
        string address,
        string method,
        Dictionary<string, string>? bodyParameters = null)
    {
        try
        {
            using var client = new HttpClient();
            using var request = new HttpRequestMessage(new HttpMethod(method), address);

            if (bodyParameters is not null)
                request.Content = JsonContent.Create(bodyParameters);

            var start = Stopwatch.GetTimestamp();
            using var response = await client.SendAsync(request);
            var elapsed = Stopwatch.GetElapsedTime(start);

            var body = await response.Content.ReadAsStringAsync();

            var dto = new EndpointResponseDto(
                address,
                method,
                (int)response.StatusCode,
                response.IsSuccessStatusCode,
                elapsed.TotalMilliseconds,
                response.Content.Headers.ContentType?.ToString(),
                body);

            var dtoString = EndpointResponseDtoHelper.PrepareString(dto);
            await docsWriter.WriteReport(dtoString);
            return dtoString;
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }
}
