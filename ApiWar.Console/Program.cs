using ApiWar.Application.Commands;
using ApiWar.Application.Proxy;
using ApiWar.Application.Reporting;
using ApiWar.Application.Testing.Factories;
using ApiWar.Application.Testing.Services;
using ApiWar.Console.Commands;
using ApiWar.Infrastructure.Commands;
using ApiWar.Infrastructure.Proxy;
using ApiWar.Infrastructure.Reporting;
using ApiWar.Infrastructure.Testing.Facades;
using ApiWar.Infrastructure.Testing.Factories;
using ApiWar.Infrastructure.Testing.Services;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

var services = new ServiceCollection();
services.AddSingleton<IProxyRotatorService, ProxyRotatorService>();
services.AddSingleton<ICommandRouter, CommandRouter>();
services.AddSingleton<IConsoleCommandDispatcher, ConsoleCommandDispatcher>();
services.AddSingleton<IProxyCommandService, ProxyCommandService>();
services.AddSingleton<ILoadCheckService, LoadCheckService>();
services.AddSingleton<ISqlInjectionUrlService, SqlInjectionUrlService>();
services.AddSingleton<IDocsWriter, DocsWriter>();
services.AddTransient<ApiTestFacade>();
services.AddTransient<WebTestFacade>();
services.AddSingleton<Func<ApiTestFacade>>(provider => () => provider.GetRequiredService<ApiTestFacade>());
services.AddSingleton<Func<WebTestFacade>>(provider => () => provider.GetRequiredService<WebTestFacade>());
services.AddSingleton<ITestFacadeFactory, TestFacadeFactory>();

using var serviceProvider = services.BuildServiceProvider();
var router = serviceProvider.GetRequiredService<ICommandRouter>();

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

    var result = await router.RouteAsync(input);
    if (result.Length > 0)
        AnsiConsole.WriteLine(result);
}
