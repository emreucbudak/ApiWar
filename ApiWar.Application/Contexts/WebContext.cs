using ApiWar.Domain.Models;

namespace ApiWar.Application.Contexts;

public static class WebContext
{
    public static JwtToken? Token { get; set; }
}
