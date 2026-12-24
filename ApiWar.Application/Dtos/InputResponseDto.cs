namespace ApiWar.Application.Dtos;

public sealed record InputResponseDto
{
    public string Address { get; init; } = string.Empty;
    public List<InputFieldResultDto> Fields { get; init; } = [];
    public string? FinalUrl { get; init; }
    public string? ErrorMessage { get; init; }
}
