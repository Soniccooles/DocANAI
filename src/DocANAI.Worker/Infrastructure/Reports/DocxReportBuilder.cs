using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace DocANAI.Worker.Infrastructure.Reports;

public sealed class DocxReportBuilder : IReportBuilder
{
    public string Extension => ".docx";
    public string ContentType => "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
    public MemoryStream Build(IReadOnlyList<ReportRow> rows)
    {
        var stream = new MemoryStream();
        
        using (var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
        {
            var mainPart = document.AddMainDocumentPart();

            var body = new Body();
            
            foreach (var row in rows.OrderBy(r => r.QuestionNumber))
            {
                body.Append(CreateParagraph($"Question {row.QuestionNumber}: {row.QuestionText}", bold: true));
                body.Append(new Paragraph());
                body.Append(CreateParagraph(row.AnswerText, bold: false));
                body.Append(new Paragraph());
            }
            
            mainPart.Document = new Document(body);
            mainPart.Document.Save();
        }

        stream.Position = 0;
        return stream;
    }
    
    private static Paragraph CreateParagraph(string text, bool bold)
    {
        var run = new Run();
        if (bold) run.Append(new RunProperties(new Bold()));

        var lines = text.Replace("\r\n", "\n").Split('\n');
        for (var i = 0; i < lines.Length; i++)
        {
            if (i > 0) run.Append(new Break());
            run.Append(new Text(lines[i]) { Space = SpaceProcessingModeValues.Preserve });
        }

        return new Paragraph(run);
    }
}