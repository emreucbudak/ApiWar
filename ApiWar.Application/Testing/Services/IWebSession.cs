using ApiWar.Application.Dtos;

namespace ApiWar.Application.Testing.Services;

public interface IWebSession
{
    Task<SessionResponseDto> CheckAsync();
    Task<LogoutResponseDto> LogoutAsync();
}
