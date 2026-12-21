namespace ApiWar.Application.Dtos;

public sealed record AuthenticationAndAuthorizationResponseDto
{
    public string AuthenticationEndpoint { get; init; } = string.Empty;
    public string AuthorizationEndpoint { get; init; } = string.Empty;
    public bool IsAuthenticated { get; init; }
    public bool? IsAuthorized { get; init; }
    public int AuthenticationStatusCode { get; init; }
    public int? AuthorizationStatusCode { get; init; }
    public double ResponseTimeMs { get; init; }
}
