using ApiWar.Application.Testing.Facades;
using ApiWar.Application.Testing.Factories;
using ApiWar.Infrastructure.Testing.Facades;

namespace ApiWar.Infrastructure.Testing.Factories;

public sealed class TestFacadeFactory(
    Func<ApiTestFacade> createApiTestFacade,
    Func<WebTestFacade> createWebTestFacade) : ITestFacadeFactory
{
    public ITestFacade Create(string testType)
    {
        ArgumentNullException.ThrowIfNull(testType);

        return testType.ToLowerInvariant() switch
        {
            "api" => createApiTestFacade(),
            "web" => createWebTestFacade(),
            _ => throw new ArgumentException("Invalid test type.", nameof(testType)),
        };
    }
}
