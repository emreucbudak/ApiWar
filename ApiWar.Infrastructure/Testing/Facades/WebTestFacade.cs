using ApiWar.Application.Testing.Facades;

namespace ApiWar.Infrastructure.Testing.Facades;

public sealed class WebTestFacade : ITestFacade
{
    public Task ExecuteAsync(string selectedOption)
    {
        return selectedOption switch
        {
            "form" => FormAsync(),
            "login" => LoginAsync(),
            "input" => InputAsync(),
            "session" => SessionAsync(),
            "sql injection" => SqlInjectionAsync(),
            _ => throw new ArgumentException("Invalid web test option.", nameof(selectedOption)),
        };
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
