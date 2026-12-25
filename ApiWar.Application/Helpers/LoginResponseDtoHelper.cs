using ApiWar.Application.Dtos;

namespace ApiWar.Application.Helpers;

public static class LoginResponseDtoHelper
{
    public static string PrepareString(LoginResponseDto dto)
    {
        const string title = "=== ApiWar Giriş Testi ===";
        if (dto == new LoginResponseDto())
            return $"{title}{Environment.NewLine}Henüz sonuç verisi yok.";

        var dtoString = $"""
            {title}
            Sayfa adresi: {(string.IsNullOrWhiteSpace(dto.Address) ? "Belirtilmedi" : dto.Address)}
            Giriş yanıtı alındı mı? {(dto.IsPageLoaded ? "Evet" : "Hayır")}
            Giriş başarılı mı? {dto.IsLoginSuccessful switch { true => "Evet", false => "Hayır", null => "Değerlendirilmedi" }}
            Yönlendirme adresi: {(string.IsNullOrWhiteSpace(dto.RedirectUrl) ? "Yok" : dto.RedirectUrl)}
            Yanıt süresi: {dto.ResponseTimeMs:F2} ms
            Hata mesajı: {(string.IsNullOrWhiteSpace(dto.ErrorMessage) ? "Yok" : dto.ErrorMessage)}
            """;

        return dtoString;
    }
}
