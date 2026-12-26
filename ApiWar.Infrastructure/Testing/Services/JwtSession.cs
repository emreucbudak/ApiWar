using System.Buffers.Text;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using ApiWar.Application.Contexts;
using ApiWar.Application.Dtos;
using ApiWar.Application.Exceptions;
using ApiWar.Application.Testing.Services;
using ApiWar.Domain.Models;

namespace ApiWar.Infrastructure.Testing.Services;

internal sealed class JwtSession : IWebSession
{
    private static readonly ConditionalWeakTable<JwtToken, JwtSession> Sessions = new();

    private static readonly HttpClient Client = new(new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseCookies = false
    }) { Timeout = TimeSpan.FromSeconds(50) };

    private readonly DateTimeOffset _startedAt = DateTimeOffset.UtcNow;

    private JwtSession() { }

    public static IWebSession? Find(JwtToken token) =>
        Sessions.TryGetValue(token, out var session) ? session : null;

    public static async Task<AuthenticationAndAuthorizationResponseDto> AuthenticateAsync(
        string loginUrl, string? authorizationUrl = null, string? jwtTokenAddress = null, Dictionary<string, string>? parameters = null)
    {

        if(parameters is null)
        {
            throw new MissedParameterException(); 
        }
        using var response = await Client.PostAsJsonAsync(loginUrl, parameters);
        var report = new AuthenticationAndAuthorizationResponseDto
        {
            AuthenticationEndpoint = loginUrl,
            AuthorizationEndpoint = authorizationUrl ?? string.Empty,
            AuthenticationStatusCode = (int)response.StatusCode
        };

        if (!response.IsSuccessStatusCode)
            return report;
     
        var token = await ReadTokenAsync(response, jwtTokenAddress!);

        if (token is null)
            return report;

        var status = await CheckAccessAsync(authorizationUrl ?? string.Empty, token);
        var allowed = IsSuccessful(status);
        report = report with
        {
            IsAuthenticated = allowed || status == HttpStatusCode.Forbidden,
            IsAuthorized = allowed ? true : status == HttpStatusCode.Forbidden ? false : null,
            AuthorizationStatusCode = (int)status,
        };

        if (allowed && logout is not null)
        {
            var jwt = new JwtToken(token);
            Sessions.Add(jwt, new JwtSession());
            WebContext.Token = jwt;
        }

        return report;
    }

    public async Task<SessionResponseDto> CheckAsync(JwtToken token)
    {
        var expired = token.ExpiresAt <= DateTimeOffset.UtcNow;
        var status = HttpStatusCode.Unauthorized;
        if (!expired)
        {
            var login = ReadEndpoint("APIWAR_LOGIN_URL");
            status = await CheckAccessAsync(ReadEndpoint("APIWAR_SESSION_URL", login), token.Value);
        }

        return new SessionResponseDto
        {
            IsSessionActive = status != HttpStatusCode.Unauthorized,
            IsSessionExpired = token.ExpiresAt.HasValue ? expired : null,
            IsNavigationSuccessful = IsSuccessful(status),
            SessionStartTime = _startedAt,
            SessionDuration = DateTimeOffset.UtcNow - _startedAt
        };
    }

    public async Task<LogoutResponseDto> LogoutAsync(JwtToken token)
    {
        var start = Stopwatch.GetTimestamp();
        var login = ReadEndpoint("APIWAR_LOGIN_URL");
        var status = await SendBearerAsync(HttpMethod.Post, ReadEndpoint("APIWAR_LOGOUT_URL", login), token.Value);
        bool? terminated = null;
        if (IsSuccessful(status) && !(token.ExpiresAt <= DateTimeOffset.UtcNow))
        {
            try
            {
                var check = await SendBearerAsync(HttpMethod.Get, ReadEndpoint("APIWAR_SESSION_URL", login), token.Value);
                terminated = check == HttpStatusCode.Unauthorized ? true : IsSuccessful(check) ? false : null;
            }
            catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException)
            {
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

    private static async Task<HttpStatusCode> CheckAccessAsync(string uri, string token)
    {
        if(!Uri.TryCreate(uri, UriKind.Absolute, out var endpoint) || endpoint.Scheme is not ("http" or "https"))
            throw new InvalidUrlException(uri);
        if(string.IsNullOrWhiteSpace(token))
            throw new MissedTokenParameters();
        var status = await SendBearerAsync(HttpMethod.Get, new Uri(uri), token);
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
    private static async Task<string> ReadTokenAsync(HttpResponseMessage response,string jwtTokenAdress) {
        var content = await response.Content.ReadAsStringAsync();
        var token = await JsonSerializer.DeserializeAsync<JsonElement>(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content)));
        var accessToken = token.GetProperty(jwtTokenAdress).ToString();

        return accessToken;
    }
    private static bool Matches(string address, Uri configured) =>
        Uri.TryCreate(address, UriKind.Absolute, out var uri) && uri.AbsoluteUri == configured.AbsoluteUri;


}
