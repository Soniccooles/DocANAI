using DocANAI.Persistence.Entities;
using DocANAI.Persistence.Entities.ProcessingTasks;
using DocANAI.Persistence.Repositories.DocumentChunks.Models;
using DocANAI.Persistence.ValueObjects;
using DocANAI.Worker.Infrastructure.Llm;
using DocANAI.Worker.Infrastructure.Llm.Ollama;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace DocANAI.Worker.Tests.UnitTests;

public class AnswerGeneratorTests
{
    [Test]
    public async Task prompt_contains_fragments_question_number_and_text()
    {
        var ollamaClient = Substitute.For<IOllamaClient>();
        var generator = new AnswerGenerator(ollamaClient, Options.Create(new OllamaSettings()));

        var question = Question.Create(IdOf<Question>.New(), IdOf<ProcessingTask>.New(), null, 7, "Какой срок поставки?");
        var chunks = new List<RelevantChunk>
        {
            new("Срок поставки 30 дней.", "contract.docx", 0, 0.9),
            new("Оплата по факту.", "terms.pdf", 3, 0.8)
        };

        await generator.GenerateAnswerAsync("gemma3:4b", chunks, question);

        await ollamaClient.Received(1).GenerateAsync(
            "gemma3:4b",
            Arg.Is<string>(prompt =>
                prompt.Contains("[Fragment 1] File: contract.docx\nСрок поставки 30 дней.") &&
                prompt.Contains("[Fragment 2] File: terms.pdf\nОплата по факту.") &&
                prompt.Contains("#7") &&
                prompt.Contains("Какой срок поставки?") &&
                prompt.Contains(AnswerGenerator.NoInformationAnswer) &&
                !prompt.Contains('{')),
            Arg.Any<CancellationToken>());
    }
}