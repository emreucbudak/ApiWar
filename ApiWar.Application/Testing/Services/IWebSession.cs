using ApiWar.Application.Dtos;
using ApiWar.Domain.Models;

namespace ApiWar.Application.Testing.Services;

public interface IWebSession
{
    Task<SessionResponseDto> CheckAsync(JwtToken token);
    Task<LogoutResponseDto> LogoutAsync(JwtToken token);
}
