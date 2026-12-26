using System.Text.Json.Serialization;

namespace ApiWar.Domain.Models;

public sealed class JwtToken(string value, DateTimeOffset? expiresAt)
{
    [JsonIgnore]
    public string Value { get; } = !string.IsNullOrWhiteSpace(value)
        ? value
        : throw new ArgumentException("Token boş olamaz.", nameof(value));

    public DateTimeOffset? ExpiresAt { get; } = expiresAt;
}
