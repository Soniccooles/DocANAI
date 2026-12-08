using DocANAI.Worker.Infrastructure.Reports;

namespace DocANAI.Worker.Tests.UnitTests;

public class ReportBuilderResolverTests
{
    private static ReportBuilderResolver CreateResolver() =>
        new([new ExcelReportBuilder(), new DocxReportBuilder()]);

    [TestCase(".xlsx", ".xlsx")]
    [TestCase("docx", ".docx")]
    [TestCase(" .DOCX ", ".docx")]
    public void resolve_returns_builder_for_supported_format(string requested, string expected)
    {
        var builder = CreateResolver().Resolve(requested);

        Assert.That(builder.Extension, Is.EqualTo(expected));
    }

    [Test]
    public void resolve_throws_for_unsupported_format_listing_supported()
    {
        var exception = Assert.Throws<NotSupportedException>(() => CreateResolver().Resolve(".pdf"));

        Assert.That(exception!.Message, Does.Contain(".xlsx").And.Contain(".docx"));
    }
}