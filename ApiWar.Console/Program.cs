using Spectre.Console;

using ApiWar.Application.Testing.Factories;
using ApiWar.Infrastructure.Testing.Factories;

ITestFacadeFactory testFacadeFactory = new TestFacadeFactory();

AnsiConsole.WriteLine();

AnsiConsole.Write(
    new FigletText("API WAR")
    {
        Color = Color.DeepSkyBlue1,
        Justification = Justify.Center,
    });

AnsiConsole.WriteLine();

AnsiConsole.Write(
    new Align(
        new Markup("[bold]ApiWar'a hoş geldiniz![/]"),
        HorizontalAlignment.Center));

AnsiConsole.Write(
    new Align(
        new Markup("[grey]ApiWar, web sitelerinizi ve API'lerinizi test etmek için geliştirilmiş bir araçtır.[/]"),
        HorizontalAlignment.Center));

AnsiConsole.Write(
    new Align(
        new Markup("[dim]Yalnızca izinli testlerde kullanılmalıdır. Yasa dışı kullanımlardan geliştirici sorumlu değildir.[/]"),
        HorizontalAlignment.Center));

AnsiConsole.WriteLine();

var menu = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
{
    ["api"] = ["Authentication", "Load", "Rate Limit", "Endpoint"],
    ["web"] = ["Form", "Login", "Input", "Session", "SQL Injection"],
};

foreach (var (type, options) in menu)
{
    AnsiConsole.MarkupLine($"[bold deepskyblue1]/{type}[/]  {string.Join(" | ", options)}");
}

AnsiConsole.MarkupLine("[dim]Örnek giriş: /api Endpoint[/]");

while (true)
{
    AnsiConsole.Markup("[bold deepskyblue1]ApiWar ➜[/] ");
    var input = Console.ReadLine();
    if (input is null)
        break;

    var parts = input.Trim().Split(' ', 2, StringSplitOptions.TrimEntries);
    if (parts.Length != 2 || !parts[0].StartsWith('/') ||
        !menu.TryGetValue(parts[0][1..], out var options))
    {
        AnsiConsole.MarkupLine("[yellow]Geçersiz giriş. Örnek: /api Endpoint[/]");
        continue;
    }

    var selectedOption = options.FirstOrDefault(option =>
        option.Equals(parts[1], StringComparison.OrdinalIgnoreCase));
    if (selectedOption is null)
    {
        AnsiConsole.MarkupLine("[yellow]Geçersiz seçenek.[/]");
        continue;
    }

    var facade = testFacadeFactory.Create(parts[0][1..]);
    await facade.ExecuteAsync(selectedOption);
}
