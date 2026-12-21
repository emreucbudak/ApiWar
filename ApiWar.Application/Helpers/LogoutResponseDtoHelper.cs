using ApiWar.Application.Dtos;

namespace ApiWar.Application.Helpers;

public static class LogoutResponseDtoHelper
{
    public static string PrepareString(LogoutResponseDto dto)
    {
        const string title = "=== ApiWar Çıkış Testi ===";
        if (dto == new LogoutResponseDto())
            return $"{title}{Environment.NewLine}Henüz sonuç verisi yok.";

        var dtoString = $"""
            {title}
            Çıkış başarılı mı? {(dto.IsLogoutSuccessful ? "Evet" : "Hayır")}
            Oturum sonlandırıldı mı? {dto.IsSessionTerminated switch { true => "Evet", false => "Hayır", null => "Değerlendirilmedi" }}
            Yönlendirme adresi: {(string.IsNullOrWhiteSpace(dto.RedirectUrl) ? "Yok" : dto.RedirectUrl)}
            Yanıt süresi: {dto.ResponseTimeMs:F2} ms
            """;

        return dtoString;
    }
}
