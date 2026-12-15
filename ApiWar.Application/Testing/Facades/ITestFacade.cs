namespace ApiWar.Application.Testing.Facades;

public interface ITestFacade
{
    Task<string> ExecuteAsync(string command, string parameter);
}
