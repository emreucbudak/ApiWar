using ApiWar.Application.Testing.Services;

namespace ApiWar.Infrastructure.Testing.Services;

public sealed class LoadCheckService : ILoadCheckService
{
    public Task CreateControls()
    {
        return Task.CompletedTask;
    }
}
