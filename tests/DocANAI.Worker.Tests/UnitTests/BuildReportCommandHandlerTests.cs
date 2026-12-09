using CSharpFunctionalExtensions;
using DocANAI.Persistence.Entities;
using DocANAI.Persistence.Entities.ProcessingTasks;
using DocANAI.Persistence.Repositories.Answers;
using DocANAI.Persistence.Repositories.Questions;
using DocANAI.Persistence.Repositories.Reports;
using DocANAI.Persistence.ValueObjects;
using DocANAI.Worker.Features.BuildReport;
using DocANAI.Worker.Infrastructure.Reports;
using DocANAI.Worker.Infrastructure.Storage;
using NSubstitute;

namespace DocANAI.Worker.Tests.UnitTests;

public class BuildReportCommandHandlerTests
{
    private const string Extension = ".test";
    private const string ContentType = "application/x-test";

    [Test]
    public async Task report_is_uploaded_and_saved_with_builder_extension_and_content_type()
    {
        var taskId = IdOf<ProcessingTask>.New();

        var questionsRepository = Substitute.For<IQuestionsRepository>();
        questionsRepository.GetByTaskIdAsync(taskId, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new List<Question>()));

        var answersRepository = Substitute.For<IAnswersRepository>();
        answersRepository.GetAnswersByTaskIdAsync(taskId, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new List<Answer>()));

        var reportsRepository = Substitute.For<IReportsRepository>();
        reportsRepository.GetByTaskIdAsync(taskId, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Maybe<Report>.None));

        var reportBuilder = Substitute.For<IReportBuilder>();
        reportBuilder.Extension.Returns(Extension);
        reportBuilder.ContentType.Returns(ContentType);
        reportBuilder.Build(Arg.Any<IReadOnlyList<ReportRow>>()).Returns(_ => new MemoryStream());

        string? uploadedName = null;
        var storage = Substitute.For<IObjectStorageService>();
        storage.UploadAsync(Arg.Do<string>(name => uploadedName = name), Arg.Any<Stream>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(string.Empty));

        var handler = new BuildReportCommandHandler(
            answersRepository, questionsRepository, reportsRepository, new ReportBuilderResolver([reportBuilder]), storage);

        await handler.Handle(new BuildReportCommand(taskId, Extension), CancellationToken.None);

        await storage.Received(1).UploadAsync(Arg.Any<string>(), Arg.Any<Stream>(), ContentType, Arg.Any<CancellationToken>());
        
        Assert.That(Path.GetExtension(uploadedName), Is.EqualTo(Extension));

        await reportsRepository.Received(1).AddAsync(
            Arg.Is<Report>(r => r.Extension == Extension && r.FilePath == uploadedName),
            Arg.Any<CancellationToken>());
    }
}