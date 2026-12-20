using ApiWar.Application.Dtos;

namespace ApiWar.Application.Helpers;

public static class EndpointResponseDtoHelper
{
    public static string PrepareString(EndpointResponseDto dto)
    {
        var dtoString = $"""
            === ApiWar Endpoint Testi ===
            İstek adresi: {dto.Address}
            HTTP metodu: {dto.Method}
            HTTP durum kodu: {dto.StatusCode}
            İstek başarılı mı? {(dto.IsSuccessStatusCode ? "Evet" : "Hayır")}
            Yanıt süresi: {dto.ResponseTimeMs:F2} ms
            İçerik türü: {dto.ContentType ?? "Belirtilmedi"}
            Yanıt gövdesi:
            {(string.IsNullOrEmpty(dto.ResponseBody) ? "(Boş)" : dto.ResponseBody)}
            """;

        return dtoString;
    }
}
