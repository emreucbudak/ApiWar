namespace ApiWar.Application.Dtos;

public sealed record SqlInjectionFormResponseDto
{
    public string TestName { get; init; } = string.Empty;
    public bool IsCompleted { get; init; }
    public string? ResultSummary { get; init; }
    public double DurationMs { get; init; }
    public string? ErrorMessage { get; init; }
}
