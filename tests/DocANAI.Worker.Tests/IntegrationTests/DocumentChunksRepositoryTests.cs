using DocANAI.Persistence.Entities;
using DocANAI.Persistence.Entities.ProcessingTasks;
using DocANAI.Persistence.Entities.Users;
using DocANAI.Persistence.Repositories.DocumentChunks;
using DocANAI.Persistence.ValueObjects;
using Pgvector;

namespace DocANAI.Worker.Tests.IntegrationTests;

public class DocumentChunksRepositoryTests : PostgresTestBase
{
    private const int Dimensions = 768;

    [Test]
    public async Task search_returns_nearest_chunks_of_own_task_only()
    {
        var user = User.Create(IdOf<User>.New(), $"integration-{Guid.NewGuid():N}", "not-a-real-hash");
        var ownTask = ProcessingTask.Create(IdOf<ProcessingTask>.New(), user.Id, SeededModelId, SeededPriorityId);
        var otherTask = ProcessingTask.Create(IdOf<ProcessingTask>.New(), user.Id, SeededModelId, SeededPriorityId);
        var ownDocument = SourceDocument.Create(
            IdOf<SourceDocument>.New(), user.Id, ownTask.Id, ".txt", "article.txt", "documents/article.txt", 5);
        var otherDocument = SourceDocument.Create(
            IdOf<SourceDocument>.New(), user.Id, otherTask.Id, ".docx", "tz.docx", "documents/tz.docx", 10);
        
        await using (var db = CreateDbContext())
        {
            db.AddRange(user, ownTask, otherTask, ownDocument, otherDocument);
            db.AddRange(
                CreateChunk(ownDocument, 0, "A1", 1f, 0.1f),
                CreateChunk(ownDocument, 1, "A2", 1f, 0.5f),
                CreateChunk(ownDocument, 2, "A3", 1f, 1f),
                CreateChunk(ownDocument, 3, "A4", 0f, 1f),
                CreateChunk(otherDocument, 0, "B1", 1f, 0f));
            await db.SaveChangesAsync();
        }

        await using var context = CreateDbContext();
        var result = await new DocumentChunksRepository(context)
            .SearchAsync(ownTask.Id, CreateEmbedding(1f, 0f), topK: 3);

        Assert.That(result.Select(c => c.Content), Is.EqualTo(new[] { "A1", "A2", "A3" }));
    }

    private static DocumentChunk CreateChunk(SourceDocument document, int index, string content, float x, float y) =>
        DocumentChunk.Create(
            IdOf<DocumentChunk>.New(), document.Id, index, content, pageNumber: null, new Vector(CreateEmbedding(x, y)));

    private static float[] CreateEmbedding(float x, float y)
    {
        var embedding = new float[Dimensions];
        embedding[0] = x;
        embedding[1] = y;
        return embedding;
    }
}
