using ApiWar.Application.Dtos;

namespace ApiWar.Application.Helpers;

public static class SqlInjectionFormResponseDtoHelper
{
    public static string PrepareString(SqlInjectionFormResponseDto dto)
    {
        var dtoString = "Deneme";
        return dtoString;
    }
}
