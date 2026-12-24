namespace ApiWar.Application.Testing.Services;

public interface ISqlInjectionUrlService
{
    string CheckAndPrepare(string url);
}
