using System.Text;
using UglyToad.PdfPig;

namespace DocANAI.Worker.Infrastructure.Parsing.Extractors;

internal sealed class PdfDocumentTextExtractor : IDocumentTextExtractor
{
    public IReadOnlyCollection<string> SupportedExtensions { get; } = [".pdf"];
    
    public Task<string> ExtractAsync(Stream content, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        using var document = PdfDocument.Open(content);
        var builder = new StringBuilder();

        foreach (var page in document.GetPages())
        {
            ct.ThrowIfCancellationRequested();
            builder.AppendLine(page.Text);
        }

        return Task.FromResult(builder.ToString().Trim());
    }
}
