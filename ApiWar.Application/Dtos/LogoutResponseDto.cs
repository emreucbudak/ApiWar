namespace ApiWar.Application.Dtos;

public sealed record LogoutResponseDto
{
    public bool IsLogoutSuccessful { get; init; }
    public bool? IsSessionTerminated { get; init; }
    public string? RedirectUrl { get; init; }
    public double ResponseTimeMs { get; init; }
}
