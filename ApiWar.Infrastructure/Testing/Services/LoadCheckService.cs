using ApiWar.Application.Testing.Services;

namespace ApiWar.Infrastructure.Testing.Services;

public sealed class LoadCheckService : ILoadCheckService
{
    public Task[] CreateControls(int count)
    {
        var tasks = new Task[count];

        return tasks;
    }
}
