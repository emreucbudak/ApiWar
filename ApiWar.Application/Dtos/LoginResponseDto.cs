namespace ApiWar.Application.Dtos;

public sealed record LoginResponseDto
{
    public string Address { get; init; } = string.Empty;
    public bool IsPageLoaded { get; init; }
    public bool? IsLoginSuccessful { get; init; }
    public string? RedirectUrl { get; init; }
    public double ResponseTimeMs { get; init; }
    public string? ErrorMessage { get; init; }
}
