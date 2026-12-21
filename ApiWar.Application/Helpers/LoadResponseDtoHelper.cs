using ApiWar.Application.Dtos;

namespace ApiWar.Application.Helpers;

public static class LoadResponseDtoHelper
{
    public static string PrepareString(LoadResponseDto dto)
    {
        const string title = "=== ApiWar Yük Testi ===";
        if (dto == new LoadResponseDto())
            return $"{title}{Environment.NewLine}Henüz sonuç verisi yok.";

        var dtoString = $"""
            {title}
            İstek adresi: {(string.IsNullOrWhiteSpace(dto.Address) ? "Belirtilmedi" : dto.Address)}
            Toplam istek sayısı: {dto.TotalRequests}
            Başarılı istek sayısı: {dto.SuccessfulRequests}
            Başarısız istek sayısı: {dto.FailedRequests}
            Başarı oranı: %{dto.SuccessRate:F2}
            Ortalama yanıt süresi: {dto.AverageResponseTimeMs:F2} ms
            En kısa yanıt süresi: {dto.MinResponseTimeMs:F2} ms
            En uzun yanıt süresi: {dto.MaxResponseTimeMs:F2} ms
            Toplam süre: {dto.TotalDurationMs:F2} ms
            """;

        return dtoString;
    }
}
