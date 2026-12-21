namespace ApiWar.Application.Dtos;

public sealed record SessionResponseDto
{
    public bool IsSessionActive { get; init; }
    public bool? IsSessionExpired { get; init; }
    public bool IsNavigationSuccessful { get; init; }
    public DateTimeOffset? SessionStartTime { get; init; }
    public TimeSpan? SessionDuration { get; init; }
}
