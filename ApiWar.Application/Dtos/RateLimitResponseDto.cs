namespace ApiWar.Application.Dtos;

public sealed record RateLimitResponseDto
{
    public string Address { get; init; } = string.Empty;
    public int ClientCount { get; init; }
    public bool? IsRateLimited { get; init; }
    public double AverageResponseTimeMs { get; init; }
}
