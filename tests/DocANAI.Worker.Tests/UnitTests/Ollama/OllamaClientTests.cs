using System.Net;
using System.Text.Json;
using DocANAI.Worker.Infrastructure.Llm.Ollama;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DocANAI.Worker.Tests.UnitTests.Ollama;

public class OllamaClientTests
{
    private sealed class CapturingHandler(string responseBody) : HttpMessageHandler
    {
        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            RequestBody = await request.Content!.ReadAsStringAsync(ct);

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseBody)
            };
        }
    }

    [Test]
    public async Task client_generate_request_contains_num_ctx_in_snake_case()
    {
        var handler = new CapturingHandler("{\"response\":\"ok\"}");
        var settings = new OllamaSettings { NumCtx = 8192 };
        var client = CreateClient(handler, settings);

        await client.GenerateAsync("testm", "testp");

        using var json = JsonDocument.Parse(handler.RequestBody!);
        var root = json.RootElement;

        Assert.Multiple(() =>
        {
            Assert.That(root.GetProperty("model").GetString(), Is.EqualTo("testm"));
            Assert.That(root.GetProperty("prompt").GetString(), Is.EqualTo("testp"));
            Assert.That(root.GetProperty("options").GetProperty("num_ctx").GetInt32(), Is.EqualTo(8192));
        });
    }

    [TestCase(true)]
    [TestCase(false)]
    public async Task embed_request_passes_truncate_flag(bool truncate)
    {
        var handler = new CapturingHandler("{\"embeddings\":[[0.1,0.2]]}");
        var settings = new OllamaSettings { EmbeddingModel = "test-embedding" };
        var client = CreateClient(handler, settings);

        await client.EmbedAsync(["query: text"], truncate);

        using var json = JsonDocument.Parse(handler.RequestBody!);

        Assert.That(json.RootElement.GetProperty("truncate").GetBoolean(), Is.EqualTo(truncate));
    }

    private static OllamaClient CreateClient(CapturingHandler handler, OllamaSettings settings)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://ollama/") };
        return new OllamaClient(httpClient, Options.Create(settings), NullLogger<OllamaClient>.Instance);
    }
}
