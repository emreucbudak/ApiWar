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
            "authentication" => AuthenticationAsync(),
            "load" => LoadAsync(),
            "rate limit" => RateLimitAsync(),
            "endpoint" => EndpointAsync(),
            _ => null,
        };

        if (task is null)
            return "Geçersiz seçenek.";

        await task;
        return string.Empty;
    }

    public async Task AuthenticationAsync()
    {
    }

    public async Task LoadAsync()
    {
    }

    public async Task RateLimitAsync()
    {
    }

    public async Task EndpointAsync()
    {
    }
}
