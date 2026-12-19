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
            "login" => LoginAsync(),
            _ when parameter.Split(' ', StringSplitOptions.RemoveEmptyEntries) is [var option, var address]
                && option.Equals("input", StringComparison.OrdinalIgnoreCase) => InputAsync(address),
            "session" => SessionAsync(),
            "sql injection url" => SqlInjectionUrlAsync(),
            "sql injection form" => SqlInjectionFormAsync(),
            _ => null,
        };

        if (task is null)
            return "Geçersiz seçenek.";

        await task;
        return string.Empty;
    }

    public async Task LoginAsync()
    {
    }

    public async Task InputAsync(string address)
    {
    }

    public async Task SessionAsync()
    {
    }

    public async Task SqlInjectionUrlAsync()
    {
    }

    public async Task SqlInjectionFormAsync()
    {
    }
}
