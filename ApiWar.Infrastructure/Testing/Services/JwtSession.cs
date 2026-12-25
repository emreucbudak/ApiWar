using System.Buffers.Text;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ApiWar.Application.Dtos;
using ApiWar.Application.Testing.Services;

namespace ApiWar.Infrastructure.Testing.Services;

internal sealed class JwtSession : IWebSession
{
    private sealed class JwtTestException(string message) : Exception(message);

    private static readonly HttpClient Client = new(new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseCookies = false
    }) { Timeout = TimeSpan.FromSeconds(50) };

    private readonly string _token;
    private readonly Uri _sessionUri;
    private readonly Uri _logoutUri;
    private readonly DateTimeOffset _startedAt = DateTimeOffset.UtcNow;
    private readonly DateTimeOffset? _expiresAt;

    private JwtSession(string token, Uri sessionUri, Uri logoutUri, DateTimeOffset? expiresAt)
    {
        _token = token;
        _sessionUri = sessionUri;
        _logoutUri = logoutUri;
        _expiresAt = expiresAt;
    }

    public static async Task<(AuthenticationAndAuthorizationResponseDto Report, IWebSession? Session)> AuthenticateAsync(
        string loginUrl, string? authorizationUrl = null, Dictionary<string, string>? parameters = null)
    {
        var login = ReadEndpoint("APIWAR_LOGIN_URL");
        var resource = ReadEndpoint("APIWAR_SESSION_URL", login);
        var logout = authorizationUrl is null ? ReadEndpoint("APIWAR_LOGOUT_URL", login) : null;
        if (!Matches(loginUrl, login) || (authorizationUrl is not null && !Matches(authorizationUrl, resource)))
            throw new JwtTestException("Adresler yapılandırılmış giriş ve korumalı kaynak adresleriyle eşleşmelidir.");

        parameters ??= ReadLoginParameters();
        var start = Stopwatch.GetTimestamp();
        using var response = await Client.PostAsJsonAsync(login, parameters);
        var report = new AuthenticationAndAuthorizationResponseDto
        {
            AuthenticationEndpoint = login.AbsoluteUri,
            AuthorizationEndpoint = resource.AbsoluteUri,
            AuthenticationStatusCode = (int)response.StatusCode,
            ResponseTimeMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds
        };

        if (!response.IsSuccessStatusCode)
            return (report, null);

        var (token, expiresAt) = await ReadTokenAsync(response.Content);
        if (token is null || expiresAt <= DateTimeOffset.UtcNow)
            return (report, null);

        // The protected resource validates the JWT. Decoding claims alone cannot establish a session.
        var status = await CheckAccessAsync(resource, token);
        var allowed = IsSuccessful(status);
        report = report with
        {
            IsAuthenticated = allowed || status == HttpStatusCode.Forbidden,
            IsAuthorized = allowed ? true : status == HttpStatusCode.Forbidden ? false : null,
            AuthorizationStatusCode = (int)status,
            ResponseTimeMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds
        };

        return (report, allowed && logout is not null ? new JwtSession(token, resource, logout, expiresAt) : null);
    }

    public async Task<SessionResponseDto> CheckAsync()
    {
        var expired = _expiresAt <= DateTimeOffset.UtcNow;
        var status = expired ? HttpStatusCode.Unauthorized : await CheckAccessAsync(_sessionUri, _token);
        return new SessionResponseDto
        {
            IsSessionActive = status != HttpStatusCode.Unauthorized,
            IsSessionExpired = _expiresAt.HasValue ? expired : null,
            IsNavigationSuccessful = IsSuccessful(status),
            SessionStartTime = _startedAt,
            SessionDuration = DateTimeOffset.UtcNow - _startedAt
        };
    }

    public async Task<LogoutResponseDto> LogoutAsync()
    {
        var start = Stopwatch.GetTimestamp();
        var status = await SendBearerAsync(HttpMethod.Post, _logoutUri, _token);
        bool? terminated = null;
        if (IsSuccessful(status) && !(_expiresAt <= DateTimeOffset.UtcNow))
        {
            try
            {
                var check = await SendBearerAsync(HttpMethod.Get, _sessionUri, _token);
                terminated = check == HttpStatusCode.Unauthorized ? true : IsSuccessful(check) ? false : null;
            }
            catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException)
            {
                // Logout succeeded, but the server's revocation status is unknown.
                terminated = null;
            }
        }

        return new LogoutResponseDto
        {
            IsLogoutSuccessful = IsSuccessful(status),
            IsSessionTerminated = terminated,
            ResponseTimeMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds
        };
    }

    private static bool IsSuccessful(HttpStatusCode status) => (int)status is >= 200 and <= 299;

    public static string DescribeError(Exception exception) => exception switch
    {
        JwtTestException => exception.Message,
        JsonException => "APIWAR_LOGIN_JSON geçerli bir JSON nesnesi olmalıdır.",
        OperationCanceledException => "JWT isteği zaman aşımına uğradı.",
        HttpRequestException => "JWT isteği tamamlanamadı. Test uygulamasının bağlantısını kontrol edin.",
        _ => "JWT oturum işlemi tamamlanamadı."
    };

    private static async Task<HttpStatusCode> CheckAccessAsync(Uri uri, string token)
    {
        var status = await SendBearerAsync(HttpMethod.Get, uri, token);
        if (!IsSuccessful(status) && status is not (HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden))
            throw new JwtTestException($"Oturum durumu değerlendirilemedi (HTTP {(int)status}).");

        return status;
    }

    private static async Task<HttpStatusCode> SendBearerAsync(HttpMethod method, Uri uri, string token)
    {
        using var request = new HttpRequestMessage(method, uri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await Client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
        return response.StatusCode;
    }

    private static Uri ReadEndpoint(string name, Uri? origin = null)
    {
        if (!Uri.TryCreate(Environment.GetEnvironmentVariable(name), UriKind.Absolute, out var uri)
            || !(uri.Scheme == Uri.UriSchemeHttps || (uri.Scheme == Uri.UriSchemeHttp && uri.IsLoopback))
            || uri.UserInfo.Length != 0 || uri.Query.Length != 0 || uri.Fragment.Length != 0)
            throw new JwtTestException($"{name} için geçerli bir HTTPS adresi tanımlayın. Yerelde HTTP kullanılabilir.");

        if (origin is not null && (uri.Scheme != origin.Scheme || uri.IdnHost != origin.IdnHost || uri.Port != origin.Port))
            throw new JwtTestException("JWT adresleri aynı protokol, sunucu ve portu kullanmalıdır.");

        return uri;
    }

    private static bool Matches(string address, Uri configured) =>
        Uri.TryCreate(address, UriKind.Absolute, out var uri) && uri.AbsoluteUri == configured.AbsoluteUri;

    private static Dictionary<string, string> ReadLoginParameters()
    {
        var json = Environment.GetEnvironmentVariable("APIWAR_LOGIN_JSON");
        if (!string.IsNullOrWhiteSpace(json) && JsonSerializer.Deserialize<Dictionary<string, string>>(json) is { Count: > 0 } values)
            return values;

        throw new JwtTestException("Test hesabı için APIWAR_LOGIN_JSON tanımlayın.");
    }

    private static async Task<(string? Token, DateTimeOffset? ExpiresAt)> ReadTokenAsync(HttpContent content)
    {
        try
        {
            using var body = await content.ReadFromJsonAsync<JsonDocument>();
            if (body is null || body.RootElement.ValueKind != JsonValueKind.Object)
                return default;

            foreach (var key in new[] { "access_token", "accessToken", "token" })
            {
                if (!body.RootElement.TryGetProperty(key, out var value) || value.ValueKind != JsonValueKind.String)
                    continue;

                var token = value.GetString()!;
                var parts = token.Split('.');
                if (parts.Length != 3 || parts.Any(part => part.Length == 0 || !Base64Url.IsValid(part)))
                    return default;

                using var header = JsonDocument.Parse(Base64Url.DecodeFromChars(parts[0]));
                if (header.RootElement.ValueKind != JsonValueKind.Object
                    || !header.RootElement.TryGetProperty("alg", out var algorithm)
                    || algorithm.ValueKind != JsonValueKind.String
                    || string.IsNullOrWhiteSpace(algorithm.GetString())
                    || string.Equals(algorithm.GetString(), "none", StringComparison.OrdinalIgnoreCase))
                    return default;

                using var claims = JsonDocument.Parse(Base64Url.DecodeFromChars(parts[1]));
                if (claims.RootElement.ValueKind != JsonValueKind.Object)
                    return default;

                if (!claims.RootElement.TryGetProperty("exp", out var exp))
                    return (token, null);
                if (exp.ValueKind != JsonValueKind.Number || !exp.TryGetInt64(out var seconds))
                    return default;

                return (token, DateTimeOffset.FromUnixTimeSeconds(seconds));
            }
        }
        catch (Exception ex) when (ex is JsonException or FormatException or ArgumentOutOfRangeException)
        {
            return default;
        }

        return default;
    }
}
