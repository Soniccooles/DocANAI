using DocANAI.Worker.Common;

namespace DocANAI.Worker.Infrastructure.Reports;

public sealed class ReportBuilderResolver(IEnumerable<IReportBuilder> builders)
{
    private readonly IReadOnlyList<IReportBuilder> _builders = builders.ToList();

    public IReportBuilder Resolve(string extension)
    {
        var normalized = FileExtension.Normalize(extension);

        return _builders.FirstOrDefault(b => b.Extension == normalized)
               ?? throw new NotSupportedException(
                   $"Report format '{extension}' is not supported. Supported: {string.Join(", ", _builders.Select(b => b.Extension))}");
    }
}