namespace ApiWar.Application.Dtos;

public sealed record SqlInjectionUrlResponseDto
{
    public string TestName { get; init; } = string.Empty;
    public string OriginalUrl { get; init; } = string.Empty;
    public string PreparedUrl { get; init; } = string.Empty;
    public bool IsCompleted { get; init; }
    public string? ErrorMessage { get; init; }
}
