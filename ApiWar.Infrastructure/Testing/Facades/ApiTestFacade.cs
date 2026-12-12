using ApiWar.Application.Testing.Facades;

namespace ApiWar.Infrastructure.Testing.Facades;

public sealed class ApiTestFacade : ITestFacade
{
    public Task ExecuteAsync(string selectedOption)
    {
        return selectedOption switch
        {
            "authentication" => AuthenticationAsync(),
            "load" => LoadAsync(),
            "rate limit" => RateLimitAsync(),
            "endpoint" => EndpointAsync(),
            _ => throw new ArgumentException("Invalid API test option.", nameof(selectedOption)),
        };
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
