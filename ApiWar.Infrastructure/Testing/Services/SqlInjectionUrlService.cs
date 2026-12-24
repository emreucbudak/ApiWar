using ApiWar.Application.Exceptions;
using ApiWar.Application.Testing.Services;

namespace ApiWar.Infrastructure.Testing.Services;

public sealed class SqlInjectionUrlService : ISqlInjectionUrlService
{
    public string CheckAndPrepare(string url)
    {
        if (!new Uri(url).Query.Contains('='))
            throw new MissingQueryParameterException(url);

        return url;
    }
}
