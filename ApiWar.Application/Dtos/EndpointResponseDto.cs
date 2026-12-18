namespace ApiWar.Application.Dtos;

public sealed record EndpointResponseDto(
    string Address,
    string Method,
    int StatusCode,
    bool IsSuccessStatusCode,
    double ResponseTimeMs,
    string? ContentType,
    string ResponseBody);
