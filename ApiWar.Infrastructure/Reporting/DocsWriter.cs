using ApiWar.Application.Contexts;
using ApiWar.Application.Reporting;

namespace ApiWar.Infrastructure.Reporting;

public sealed class DocsWriter : IDocsWriter
{
    public Task WriteReport(string text)
    {
        var filePath = ConsoleContext.FilePath;
        if (string.IsNullOrWhiteSpace(filePath))
            return Task.CompletedTask;

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        return File.AppendAllTextAsync(filePath, text + Environment.NewLine);
    }
}
