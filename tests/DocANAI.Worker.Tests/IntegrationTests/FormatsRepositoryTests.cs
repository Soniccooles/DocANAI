using DocANAI.Persistence.Entities.Formats;
using DocANAI.Persistence.Repositories.Formats;

namespace DocANAI.Worker.Tests.IntegrationTests;

public class FormatsRepositoryTests : PostgresTestBase
{
    [Test]
    public async Task get_by_role_returns_formats_with_that_role_including_multi_role_formats()
    {
        var inputOnly = CreateFormat(FileRoles.Input);
        var outputOnly = CreateFormat(FileRoles.Output);
        var inputOutput = CreateFormat(FileRoles.InputOutput);

        await using (var db = CreateDbContext())
        {
            db.AddRange(inputOnly, outputOnly, inputOutput);
            await db.SaveChangesAsync();
        }

        await using var context = CreateDbContext();
        var repository = new FormatsRepository(context);

        var testExtensions = new[] { inputOnly.Extension, outputOnly.Extension, inputOutput.Extension };
        var input = (await repository.GetByRoleAsync(FileRoles.Input))
            .Select(f => f.Extension)
            .Where(testExtensions.Contains);
        var output = (await repository.GetByRoleAsync(FileRoles.Output))
            .Select(f => f.Extension)
            .Where(testExtensions.Contains);

        Assert.Multiple(() =>
        {
            Assert.That(input, Is.EquivalentTo(new[] { inputOnly.Extension, inputOutput.Extension }));
            Assert.That(output, Is.EquivalentTo(new[] { outputOnly.Extension, inputOutput.Extension }));
        });
    }

    private static Format CreateFormat(FileRoles roles) =>
        Format.Create($".t{Guid.NewGuid():N}"[..10], 1024, "application/octet-stream", roles);
}