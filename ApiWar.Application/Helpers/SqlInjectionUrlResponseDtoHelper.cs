using ApiWar.Application.Dtos;

namespace ApiWar.Application.Helpers;

public static class SqlInjectionUrlResponseDtoHelper
{
    public static string PrepareString(SqlInjectionUrlResponseDto dto)
    {
        const string title = "=== ApiWar URL Üzerinden SQL Enjeksiyonu Testi ===";
        if (dto == new SqlInjectionUrlResponseDto())
            return $"{title}{Environment.NewLine}Henüz sonuç verisi yok.";

        var dtoString = $"""
            {title}
            Test adı: {(string.IsNullOrWhiteSpace(dto.TestName) ? "Belirtilmedi" : dto.TestName)}
            Test tamamlandı mı? {(dto.IsCompleted ? "Evet" : "Hayır")}
            Sonuç özeti: {(string.IsNullOrWhiteSpace(dto.ResultSummary) ? "Henüz sonuç yok" : dto.ResultSummary)}
            Test süresi: {dto.DurationMs:F2} ms
            Hata mesajı: {(string.IsNullOrWhiteSpace(dto.ErrorMessage) ? "Yok" : dto.ErrorMessage)}
            """;

        return dtoString;
    }
}
