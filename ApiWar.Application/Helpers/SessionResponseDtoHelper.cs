using ApiWar.Application.Dtos;

namespace ApiWar.Application.Helpers;

public static class SessionResponseDtoHelper
{
    public static string PrepareString(SessionResponseDto dto)
    {
        const string title = "=== ApiWar Oturum Testi ===";
        if (dto == new SessionResponseDto())
            return $"{title}{Environment.NewLine}Henüz sonuç verisi yok.";

        var dtoString = $"""
            {title}
            Oturum aktif mi? {(dto.IsSessionActive ? "Evet" : "Hayır")}
            Oturumun süresi doldu mu? {dto.IsSessionExpired switch { true => "Evet", false => "Hayır", null => "Değerlendirilmedi" }}
            Korumalı kaynağa erişildi mi? {(dto.IsNavigationSuccessful ? "Evet" : "Hayır")}
            Oturum başlangıcı: {dto.SessionStartTime?.ToString("dd.MM.yyyy HH:mm:ss zzz") ?? "Belirtilmedi"}
            Oturum süresi: {dto.SessionDuration?.ToString("c") ?? "Ölçülmedi"}
            """;

        return dtoString;
    }
}
