using ApiWar.Application.Testing.Facades;

namespace ApiWar.Infrastructure.Testing.Facades;

public sealed class WebTestFacade : ITestFacade
{
    public async Task<string> ExecuteAsync(string command, string parameter)
    {
        if (string.IsNullOrWhiteSpace(parameter))
            return $"/{command} için bir seçenek belirtin.";

        var task = parameter.ToLowerInvariant() switch
        {
            "form" => FormAsync(),
            "login" => LoginAsync(),
            "input" => InputAsync(),
            "session" => SessionAsync(),
            "sql injection" => SqlInjectionAsync(),
            _ => null,
        };

        if (task is null)
            return "Geçersiz seçenek.";

        await task;
        return string.Empty;
    }

    public async Task FormAsync()
    {
    }

    public async Task LoginAsync()
    {
    }

    public async Task InputAsync()
    {
    }

    public async Task SessionAsync()
    {
    }

    public async Task SqlInjectionAsync()
    {
    }
}
