namespace ApiWar.Application.Dtos;

public sealed record LoadResponseDto
{
    public string Address { get; init; } = string.Empty;
    public int TotalRequests { get; init; }
    public int SuccessfulRequests { get; init; }
    public int FailedRequests { get; init; }
    public double AverageResponseTimeMs { get; init; }
    public double MinResponseTimeMs { get; init; }
    public double MaxResponseTimeMs { get; init; }
    public double P50ResponseTimeMs { get; init; }
    public double P90ResponseTimeMs { get; init; }
    public double SuccessRate { get; init; }
}
