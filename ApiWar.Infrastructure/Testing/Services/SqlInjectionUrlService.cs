using ApiWar.Application.Exceptions;
using ApiWar.Application.Testing.Services;

namespace ApiWar.Infrastructure.Testing.Services;

public sealed class SqlInjectionUrlService : ISqlInjectionUrlService
{
    public string CheckAndPrepare(string url)
    {
        if (!new Uri(url).Query.Contains('='))
            throw new MissingQueryParameterException(url);
        var changingParameter = new Uri(url).Query.Split('&');
        //https://vettingo.com/jobs?city=Trabzon&workType=Remote&page=1&pageSize=10 */  
        foreach(var param in changingParameter)
        {
            var newParam = param.Split('=')[1];
            url = url.Replace(newParam, "1' or '1'='1");
        }
        return url;
    }
}
