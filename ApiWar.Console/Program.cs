using ApiWar.Infrastructure.Commands;
using ApiWar.Infrastructure.Testing.Factories;
using Spectre.Console;

var dispatcher = new CommandDispatcher(new TestFacadeFactory());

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

AnsiConsole.Cursor.MoveDown(2);

while (true)
{
    AnsiConsole.Markup("[bold deepskyblue1]ApiWar =>[/] ");
    var input = Console.ReadLine();
    if (input is null)
        break;

    var result = await dispatcher.RunAsync(input);
    if (result.Length > 0)
        AnsiConsole.WriteLine(result);
}
