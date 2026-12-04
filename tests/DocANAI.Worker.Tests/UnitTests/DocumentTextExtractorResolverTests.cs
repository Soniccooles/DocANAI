using System.Text;
using DocANAI.Worker.Infrastructure.Parsing;
using DocANAI.Worker.Infrastructure.Parsing.Extractors;

namespace DocANAI.Worker.Tests.UnitTests;

public class DocumentTextExtractorResolverTests
{
    private static DocumentTextExtractorResolver CreateResolver() =>
        new([new TxtDocumentTextExtractor(), new MdDocumentTextExtractor()]);

    [TestCase("txt")]
    [TestCase(".TXT")]
    [TestCase("md")]
    [TestCase(" .md ")]
    public async Task resolved_extractor_for_supported_extension_returns_text(string extension)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("hello"));

        var result = await CreateResolver().Resolve(extension).ExtractAsync(stream);

        Assert.That(result, Is.EqualTo("hello"));
    }

    [Test]
    public void resolve_unsupported_extension_throws_with_supported_list()
    {
        var exception = Assert.Throws<NotSupportedException>(() => CreateResolver().Resolve(".xlsx"));

        Assert.That(exception!.Message, Does.Contain(".txt").And.Contain(".md"));
    }
}