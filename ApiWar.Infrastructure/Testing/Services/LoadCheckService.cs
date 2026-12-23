using ApiWar.Application.Testing.Services;

namespace ApiWar.Infrastructure.Testing.Services;

public sealed class LoadCheckService : ILoadCheckService
{
    public Task<RequestResult>[] CreateControls(int count)
    {
        var tasks = new Task<RequestResult>[count];

        return tasks;
    }
}
