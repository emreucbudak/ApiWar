using System.Globalization;
using System.Text;
using ApiWar.Application.Contexts;
using ApiWar.Application.Reporting;

namespace ApiWar.Infrastructure.Reporting;

public sealed class DocsWriter : IDocsWriter
{
    private const string ReportExtension = ".txt";

    public async Task<string> WriteReport(string text)
    {
        var selectedPath = ConsoleContext.FilePath;
        if (string.IsNullOrWhiteSpace(selectedPath))
            return text;

        try
        {
            await CreateReport(selectedPath, text);
            return text;
        }
        catch (Exception ex)
        {
            return $"{text}{Environment.NewLine}{Environment.NewLine}Uyarı: Rapor dosyaya yazılamadı. {ex.Message}";
        }
    }

    private static async Task CreateReport(string selectedPath, string text)
    {
        var fullPath = Path.GetFullPath(selectedPath);
        var isFile = fullPath.EndsWith(ReportExtension, StringComparison.OrdinalIgnoreCase) && !Directory.Exists(fullPath);
        var directory = isFile ? Path.GetDirectoryName(fullPath)! : fullPath;
        var name = isFile
            ? Path.GetFileNameWithoutExtension(fullPath)
            : $"{DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}-taramasonucu";

        Directory.CreateDirectory(directory);

        var reportPath = Path.Combine(directory, name + ReportExtension);
        for (var number = 2; Path.Exists(reportPath); number++)
            reportPath = Path.Combine(directory, $"{name}-{number}{ReportExtension}");

        await using var stream = new FileStream(reportPath, FileMode.CreateNew, FileAccess.Write);
        await stream.WriteAsync(Encoding.UTF8.GetBytes(text + Environment.NewLine));
    }
}
