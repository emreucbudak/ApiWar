using ApiWar.Application.Reporting;

namespace ApiWar.Infrastructure.Reporting;

public sealed class DocsWriter : IDocsWriter
{
    public Task WriteReport()
    {
        return Task.CompletedTask;
    }
}
