namespace ApiWar.Application.Dtos;

public sealed record InputResponseDto
{
    public string Address { get; init; } = string.Empty;
    public int TotalInputCount { get; init; }
    public int RequiredInputCount { get; init; }
    public int DisabledInputCount { get; init; }
    public int ReadOnlyInputCount { get; init; }
    public List<string> InputTypes { get; init; } = [];
    public bool? HasValidation { get; init; }
}
