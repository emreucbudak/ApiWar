namespace ApiWar.Application.Reporting;

public interface IDocsWriter
{
    Task<string> WriteReport(string text);
}
