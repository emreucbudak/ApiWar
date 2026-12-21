using ApiWar.Application.Dtos;

namespace ApiWar.Application.Helpers;

public static class InputResponseDtoHelper
{
    public static string PrepareString(InputResponseDto dto)
    {
        const string title = "=== ApiWar Girdi Alanları Testi ===";
        if (string.IsNullOrWhiteSpace(dto.Address) && dto.InputTypes is not { Count: > 0 }
            && dto.TotalInputCount == 0 && dto.RequiredInputCount == 0
            && dto.DisabledInputCount == 0 && dto.ReadOnlyInputCount == 0 && dto.HasValidation is null)
            return $"{title}{Environment.NewLine}Henüz sonuç verisi yok.";

        var dtoString = $"""
            {title}
            Sayfa adresi: {(string.IsNullOrWhiteSpace(dto.Address) ? "Belirtilmedi" : dto.Address)}
            Toplam alan sayısı: {dto.TotalInputCount}
            Zorunlu alan sayısı: {dto.RequiredInputCount}
            Devre dışı alan sayısı: {dto.DisabledInputCount}
            Salt okunur alan sayısı: {dto.ReadOnlyInputCount}
            Girdi türleri: {(dto.InputTypes is { Count: > 0 } ? string.Join(", ", dto.InputTypes) : "Belirtilmedi")}
            Girdi doğrulaması var mı? {dto.HasValidation switch { true => "Evet", false => "Hayır", null => "Değerlendirilmedi" }}
            """;

        return dtoString;
    }
}
