using ApiWar.Application.Dtos;

namespace ApiWar.Application.Helpers;

public static class InputResponseDtoHelper
{
    public static string PrepareString(InputResponseDto dto)
    {
        const string title = "=== ApiWar Girdi Alanları Testi ===";
        if (string.IsNullOrWhiteSpace(dto.Address) && dto.Fields.Count == 0
            && string.IsNullOrWhiteSpace(dto.FinalUrl) && string.IsNullOrWhiteSpace(dto.ErrorMessage))
            return $"{title}{Environment.NewLine}Henüz sonuç verisi yok.";

        var fields = dto.Fields.Count > 0
            ? string.Join(Environment.NewLine, dto.Fields.Select(PrepareField))
            : "Doldurulan alan yok";

        var dtoString = $"""
            {title}
            Sayfa adresi: {(string.IsNullOrWhiteSpace(dto.Address) ? "Belirtilmedi" : dto.Address)}
            {fields}
            Gönderdikten sonraki adres: {(string.IsNullOrWhiteSpace(dto.FinalUrl) ? "Belirtilmedi" : dto.FinalUrl)}
            Sayfadaki hata: {(string.IsNullOrWhiteSpace(dto.ErrorMessage) ? "Yok" : dto.ErrorMessage)}
            """;

        return dtoString;
    }

    private static string PrepareField(InputFieldResultDto field)
    {
        var fieldString = $"{field.Selector}: {field.Value} | Bulundu: {(field.IsFound ? "Evet" : "Hayır")} | Geçerli: {field.IsValid switch { true => "Evet", false => "Hayır", null => "Değerlendirilmedi" }}";

        return string.IsNullOrWhiteSpace(field.ValidationMessage)
            ? fieldString
            : $"{fieldString} | Mesaj: {field.ValidationMessage}";
    }
}
