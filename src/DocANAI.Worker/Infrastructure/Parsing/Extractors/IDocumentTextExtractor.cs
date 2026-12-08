namespace DocANAI.Worker.Infrastructure.Parsing.Extractors;

public interface IDocumentTextExtractor
{
    IReadOnlyCollection<string> SupportedExtensions { get; }

    Task<string> ExtractAsync(Stream content, CancellationToken ct = default);
}