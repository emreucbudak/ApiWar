namespace ApiWar.Application.Commands;

public interface ICommandDispatcher
{
    Task<string> RunAsync(string input);
}
