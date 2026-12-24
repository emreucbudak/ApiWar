namespace ApiWar.Application.Dtos;

public sealed record InputFieldResultDto
{
    public string Selector { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
    public bool IsFound { get; init; }
    public bool? IsValid { get; init; }
    public string? ValidationMessage { get; init; }
}
