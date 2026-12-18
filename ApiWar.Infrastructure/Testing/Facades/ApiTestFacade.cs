using System.Diagnostics;
using System.Net.Http.Json;
using ApiWar.Application.Dtos;
using ApiWar.Application.Testing.Facades;

namespace ApiWar.Infrastructure.Testing.Facades;

public sealed class ApiTestFacade : ITestFacade
{
    public async Task<string> ExecuteAsync(string command, string parameter)
    {
        if (string.IsNullOrWhiteSpace(parameter))
            return $"/{command} için bir seçenek belirtin.";

        var task = parameter.ToLowerInvariant() switch
        {
            "authentication" => AuthenticationAndAuthorizationAsync(),
            "load" => LoadAsync(),
            "rate limit" => RateLimitAsync(),
            _ when parameter.Split(' ', StringSplitOptions.RemoveEmptyEntries) is [var option, var address, var method]
                && option.Equals("endpoint", StringComparison.OrdinalIgnoreCase) => EndpointAsync(address, method),
            _ => null,
        };

        if (task is null)
            return "Geçersiz seçenek.";

        await task;
        return string.Empty;
    }

    public async Task AuthenticationAndAuthorizationAsync(
        Dictionary<string, string>? authenticationParameters = null)
    {
    }

    public async Task LoadAsync()
    {
    }

    public async Task RateLimitAsync()
    {
    }

    public async Task<EndpointResponseDto> EndpointAsync(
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

            return new EndpointResponseDto(
                address,
                method,
                (int)response.StatusCode,
                response.IsSuccessStatusCode,
                elapsed.TotalMilliseconds,
                response.Content.Headers.ContentType?.ToString(),
                body);
        }
        catch
        {
            throw;
        }
    }
}
