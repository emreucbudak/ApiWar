namespace ApiWar.Application.Reporting;

public interface IDocsWriter
{
    Task WriteReport(string text);
}
