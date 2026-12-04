namespace DocANAI.Worker.Infrastructure.Reports;

public interface IReportBuilder
{
    string Extension { get; }
    string ContentType { get; }
    MemoryStream Build(IReadOnlyList<ReportRow> rows);
}
