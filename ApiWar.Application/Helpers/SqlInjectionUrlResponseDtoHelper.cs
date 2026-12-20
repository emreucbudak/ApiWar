using ApiWar.Application.Dtos;

namespace ApiWar.Application.Helpers;

public static class SqlInjectionUrlResponseDtoHelper
{
    public static string PrepareString(SqlInjectionUrlResponseDto dto)
    {
        var dtoString = "Deneme";
        return dtoString;
    }
}
