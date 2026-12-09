using DocANAI.Worker.Infrastructure.Reports;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace DocANAI.Worker.Tests.UnitTests;

public class DocxReportBuilderTests
{
    [Test]
    public void report_contains_every_question_and_answer_in_question_order()
    {
        var rows = new List<ReportRow>
        {
            new(2, "What roles exist?", "Storekeeper\nLogistician\nAdministrator"),
            new(1, "Who is the customer?", "Northern Wind LLC")
        };

        using var stream = new DocxReportBuilder().Build(rows);
        var paragraphs = ReadParagraphs(stream);

        var firstQuestion = paragraphs.FindIndex(p => p.Contains("Who is the customer?"));
        var secondQuestion = paragraphs.FindIndex(p => p.Contains("What roles exist?"));

        Assert.Multiple(() =>
        {
            Assert.That(firstQuestion, Is.GreaterThanOrEqualTo(0));
            Assert.That(secondQuestion, Is.GreaterThan(firstQuestion));
            Assert.That(paragraphs, Does.Contain("Northern Wind LLC"));
            Assert.That(paragraphs, Does.Contain("Storekeeper\nLogistician\nAdministrator"));
        });
    }

    private static List<string> ReadParagraphs(Stream stream)
    {
        using var document = WordprocessingDocument.Open(stream, false);

        return document.MainDocumentPart!.Document.Body!
            .Elements<Paragraph>()
            .Select(p => string.Concat(p.Descendants().Select(e => e switch
            {
                Text text => text.Text,
                Break => "\n",
                _ => string.Empty
            })))
            .Where(text => text.Length > 0)
            .ToList();
    }
}