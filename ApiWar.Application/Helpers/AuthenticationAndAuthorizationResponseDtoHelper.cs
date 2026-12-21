using ApiWar.Application.Dtos;

namespace ApiWar.Application.Helpers;

public static class AuthenticationAndAuthorizationResponseDtoHelper
{
    public static string PrepareString(AuthenticationAndAuthorizationResponseDto dto)
    {
        const string title = "=== ApiWar Kimlik Doğrulama ve Yetkilendirme Testi ===";
        if (dto == new AuthenticationAndAuthorizationResponseDto())
            return $"{title}{Environment.NewLine}Henüz sonuç verisi yok.";

        var dtoString = $"""
            {title}
            Kimlik doğrulama adresi: {(string.IsNullOrWhiteSpace(dto.AuthenticationEndpoint) ? "Belirtilmedi" : dto.AuthenticationEndpoint)}
            Kimlik doğrulandı mı? {(dto.IsAuthenticated ? "Evet" : "Hayır")}
            Kimlik doğrulama HTTP durum kodu: {(dto.AuthenticationStatusCode > 0 ? dto.AuthenticationStatusCode.ToString() : "Alınmadı")}
            Yetkilendirme adresi: {(string.IsNullOrWhiteSpace(dto.AuthorizationEndpoint) ? "Belirtilmedi" : dto.AuthorizationEndpoint)}
            Erişim izni verildi mi? {dto.IsAuthorized switch { true => "Evet", false => "Hayır", null => "Değerlendirilmedi" }}
            Yetkilendirme HTTP durum kodu: {dto.AuthorizationStatusCode?.ToString() ?? "Alınmadı"}
            Yanıt süresi: {dto.ResponseTimeMs:F2} ms
            """;

        return dtoString;
    }
}
