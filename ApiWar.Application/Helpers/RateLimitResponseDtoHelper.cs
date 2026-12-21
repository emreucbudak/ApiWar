using ApiWar.Application.Dtos;

namespace ApiWar.Application.Helpers;

public static class RateLimitResponseDtoHelper
{
    public static string PrepareString(RateLimitResponseDto dto)
    {
        const string title = "=== ApiWar İstek Sınırı Testi ===";
        if (dto == new RateLimitResponseDto())
            return $"{title}{Environment.NewLine}Henüz sonuç verisi yok.";

        var dtoString = $"""
            {title}
            İstek adresi: {(string.IsNullOrWhiteSpace(dto.Address) ? "Belirtilmedi" : dto.Address)}
            İstemci sayısı: {dto.ClientCount}
            İstekler sınırlandırıldı mı? {dto.IsRateLimited switch { true => "Evet", false => "Hayır", null => "Değerlendirilmedi" }}
            HTTP durum kodu: {dto.StatusCode?.ToString() ?? "Alınmadı"}
            Yanıt süresi: {dto.ResponseTimeMs:F2} ms
            """;

        return dtoString;
    }
}
