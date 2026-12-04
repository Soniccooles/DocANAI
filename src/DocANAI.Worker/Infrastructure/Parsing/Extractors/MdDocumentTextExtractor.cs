using System.Text;

namespace DocANAI.Worker.Infrastructure.Parsing.Extractors;

internal sealed class MdDocumentTextExtractor : IDocumentTextExtractor
{
    public IReadOnlyCollection<string> SupportedExtensions { get; } = [".md"];
    
    public async Task<string> ExtractAsync(Stream content, CancellationToken ct =  default)
    {
        byte[] bytes = await TextDocumentDecoder.ReadAllBytesAsync(content, ct);

        (Encoding encoding, int bomLength) = TextDocumentDecoder.DefineEncoding(bytes);
        
        TextDocumentDecoder.ValidateFile(bytes, encoding);

        string result = TextDocumentDecoder.DecodeAndNormalize(bytes, encoding, bomLength);

        if (string.IsNullOrWhiteSpace(result)) throw new InvalidDataException("Файл пуст");

        return result.Trim();
    }
}