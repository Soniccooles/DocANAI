using DocANAI.Persistence.Entities;
using DocANAI.Persistence.Repositories.DocumentChunks.Models;
using DocANAI.Worker.Infrastructure.Llm.Ollama;
using Microsoft.Extensions.Options;

namespace DocANAI.Worker.Infrastructure.Llm;

public sealed class AnswerGenerator(IOllamaClient ollamaClient, IOptions<OllamaSettings> options) : IAnswerGenerator
{
    public const string NoInformationAnswer = "The document does not contain enough information.";

    private readonly string _template = File.ReadAllText(
        Path.Combine(AppContext.BaseDirectory, options.Value.AnswerPromptPath));

    public Task<string> GenerateAnswerAsync(
        string modelName,
        IReadOnlyList<RelevantChunk> chunks,
        Question question,
        CancellationToken ct = default)
    {
        var prompt = BuildPrompt(chunks, question);
        return ollamaClient.GenerateAsync(modelName, prompt, ct);
    }

    private string BuildPrompt(IReadOnlyList<RelevantChunk> chunks, Question question) =>
        _template
            .Replace("{no_information_answer}", NoInformationAnswer)
            .Replace("{question_number}", question.QuestionNumber.ToString())
            .Replace("{question}", question.Text)
            .Replace("{fragments}", BuildFragmentsBlock(chunks));

    private static string BuildFragmentsBlock(IReadOnlyList<RelevantChunk> chunks) =>
        string.Join("\n\n", chunks.Select((chunk, index) =>
            $"[Fragment {index + 1}] File: {chunk.Filename}\n{chunk.Content}"));
}
