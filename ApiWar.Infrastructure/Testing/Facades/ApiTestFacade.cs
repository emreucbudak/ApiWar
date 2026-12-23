using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using ApiWar.Application.Dtos;
using ApiWar.Application.Exceptions;
using ApiWar.Application.Helpers;
using ApiWar.Application.Proxy;
using ApiWar.Application.Reporting;
using ApiWar.Application.Testing.Facades;
using ApiWar.Application.Testing.Services;

namespace ApiWar.Infrastructure.Testing.Facades;

public sealed class ApiTestFacade(
    ILoadCheckService loadCheckService,
    IProxyRotatorService proxyRotatorService,
    IDocsWriter docsWriter) : ITestFacade
{
    private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(50);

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
            if (!Uri.TryCreate(authenticationEndpoint, UriKind.Absolute, out var authenticationUri) || authenticationUri.Scheme is not ("http" or "https"))
                throw new InvalidUrlException(authenticationEndpoint);

            if (!Uri.TryCreate(authorizationTestEndpoint, UriKind.Absolute, out var authorizationUri) || authorizationUri.Scheme is not ("http" or "https"))
                throw new InvalidUrlException(authorizationTestEndpoint);

            using var client = new HttpClient { Timeout = RequestTimeout };
            using var request = new HttpRequestMessage(HttpMethod.Post, authenticationEndpoint);

            if (authenticationParameters is not null)
                request.Content = JsonContent.Create(authenticationParameters);

            using var response = await SendAsync(client, request);

            var dtoString = AuthenticationAndAuthorizationResponseDtoHelper.PrepareString(
                new AuthenticationAndAuthorizationResponseDto());
            return await docsWriter.WriteReport(dtoString);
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
            if (!Uri.TryCreate(address, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
                throw new InvalidUrlException(address);

            var tasks = loadCheckService.CreateControls(requestCount);
            using var client = new HttpClient { Timeout = RequestTimeout };

            for (var i = 0; i < tasks.Length; i++)
                tasks[i] = SendGetAsync(client, address, proxyRotatorService.GetNextProxy()?.Address);

            var results = await Task.WhenAll(tasks);
            var responseTimes = results
                .Where(result => result.StatusCode != 0)
                .Select(result => result.ResponseTimeMs)
                .Order()
                .DefaultIfEmpty()
                .ToArray();
            var successfulRequests = results.Count(result => result.StatusCode is >= 200 and <= 299);

            var dto = new LoadResponseDto
            {
                Address = address,
                TotalRequests = requestCount,
                SuccessfulRequests = successfulRequests,
                FailedRequests = requestCount - successfulRequests,
                SuccessRate = successfulRequests * 100.0 / requestCount,
                AverageResponseTimeMs = responseTimes.Average(),
                MinResponseTimeMs = responseTimes[0],
                MaxResponseTimeMs = responseTimes[^1],
                P50ResponseTimeMs = responseTimes[(int)Math.Ceiling(responseTimes.Length * 0.5m) - 1],
                P90ResponseTimeMs = responseTimes[(int)Math.Ceiling(responseTimes.Length * 0.9m) - 1],
            };

            var dtoString = LoadResponseDtoHelper.PrepareString(dto);
            return await docsWriter.WriteReport(dtoString);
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
            if (!Uri.TryCreate(address, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
                throw new InvalidUrlException(address);

            var tasks = loadCheckService.CreateControls(clientCount);
            using var client = new HttpClient { Timeout = RequestTimeout };

            for (var i = 0; i < tasks.Length; i++)
                tasks[i] = SendGetAsync(client, address);

            var results = await Task.WhenAll(tasks);
            var answered = results.Where(result => result.StatusCode != 0).ToArray();

            var dto = new RateLimitResponseDto
            {
                Address = address,
                ClientCount = clientCount,
                IsRateLimited = answered.Length == 0 ? null : answered.Any(result => result.StatusCode == 429),
                AverageResponseTimeMs = answered.Select(result => result.ResponseTimeMs).DefaultIfEmpty().Average(),
            };

            var dtoString = RateLimitResponseDtoHelper.PrepareString(dto);
            return await docsWriter.WriteReport(dtoString);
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
            if (!Uri.TryCreate(address, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
                throw new InvalidUrlException(address);

            using var client = new HttpClient { Timeout = RequestTimeout };
            using var request = new HttpRequestMessage(CreateMethod(method), address);

            if (bodyParameters is not null)
                request.Content = JsonContent.Create(bodyParameters);

            var start = Stopwatch.GetTimestamp();
            using var response = await SendAsync(client, request);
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
            return await docsWriter.WriteReport(dtoString);
        }
        catch (Exception ex)
        {
            return $"Bir hatayla karşılaştık. Hata mesajı: {ex.Message}";
        }
    }

    private static HttpMethod CreateMethod(string method)
    {
        try
        {
            return new HttpMethod(method);
        }
        catch (FormatException)
        {
            throw new InvalidHttpMethodException(method);
        }
    }

    private static async Task<RequestResult> SendGetAsync(HttpClient client, string address, string? proxy = null)
    {
        try
        {
            using var proxyClient = proxy is null
                ? null
                : new HttpClient(new HttpClientHandler { Proxy = new WebProxy(proxy) }) { Timeout = RequestTimeout };
            using var request = new HttpRequestMessage(HttpMethod.Get, address);

            var start = Stopwatch.GetTimestamp();
            using var response = await SendAsync(proxyClient ?? client, request);
            var elapsed = Stopwatch.GetElapsedTime(start);

            return new RequestResult((int)response.StatusCode, elapsed.TotalMilliseconds);
        }
        catch (Exception ex) when (ex is HttpRequestException or RequestTimeoutException or UriFormatException or NotSupportedException)
        {
            return new RequestResult(0, 0);
        }
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, HttpRequestMessage request)
    {
        try
        {
            return await client.SendAsync(request);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            throw new RequestTimeoutException(request.RequestUri!.OriginalString);
        }
    }
}
