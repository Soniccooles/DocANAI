using DocANAI.Worker.Infrastructure.Parsing.Extractors;

namespace DocANAI.Worker.Infrastructure.Parsing;

public sealed class DocumentTextExtractorResolver(IEnumerable<IDocumentTextExtractor> extractors)
{
    private readonly IReadOnlyList<IDocumentTextExtractor> _extractors = extractors.ToList();

    public IDocumentTextExtractor Resolve(string extension)
    {
        var normalized = Normalize(extension);

        return _extractors.FirstOrDefault(e => e.SupportedExtensions.Contains(normalized))
               ?? throw new NotSupportedException(
                   $"Document format '{extension}' is not supported. Supported: {string.Join(", ", _extractors.SelectMany(e => e.SupportedExtensions))}");
    }

    private static string Normalize(string extension)
    {
        var trimmed = extension.Trim().ToLowerInvariant();
        return trimmed.StartsWith('.') ? trimmed : "." + trimmed;
    }
}
