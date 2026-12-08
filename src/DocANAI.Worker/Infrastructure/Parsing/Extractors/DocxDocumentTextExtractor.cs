using DocumentFormat.OpenXml.Packaging;

namespace DocANAI.Worker.Infrastructure.Parsing.Extractors;

internal sealed class DocxDocumentTextExtractor : IDocumentTextExtractor
{
    public IReadOnlyCollection<string> SupportedExtensions { get; } = [".docx"];
    
    public Task<string> ExtractAsync(Stream content, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        using var document = WordprocessingDocument.Open(content, false);
        var body = document.MainDocumentPart?.Document.Body;
        var text = body?.InnerText ?? string.Empty;

        return Task.FromResult(text.Trim());
    }
}
