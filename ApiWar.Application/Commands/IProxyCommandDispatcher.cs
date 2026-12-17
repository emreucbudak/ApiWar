namespace ApiWar.Application.Commands;

public interface IProxyCommandDispatcher
{
    Task<string> DispatchAsync(string command, string parameter);
}
