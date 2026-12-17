namespace ApiWar.Application.Commands;

public interface ICommandRouter
{
    Task<string> RouteAsync(string input);
}
