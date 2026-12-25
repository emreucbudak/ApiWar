using ApiWar.Application.Testing.Services;

namespace ApiWar.Application.Contexts;

public static class WebContext
{
    public static IWebSession? Current { get; set; }
}
