namespace ApiWar.Application.Commands;

public interface IConsoleCommandDispatcher
{
    string Dispatch(string command, string parameter);
}
