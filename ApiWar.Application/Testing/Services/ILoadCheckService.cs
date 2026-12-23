namespace ApiWar.Application.Testing.Services;

public interface ILoadCheckService
{
    Task<RequestResult>[] CreateControls(int count);
}
