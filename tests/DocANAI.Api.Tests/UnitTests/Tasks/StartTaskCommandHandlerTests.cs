using CSharpFunctionalExtensions;
using DocANAI.Api.Features.Tasks.StartTask;
using DocANAI.Contracts.Messages;
using DocANAI.Persistence.Entities;
using DocANAI.Persistence.Entities.Formats;
using DocANAI.Persistence.Entities.Priorities;
using DocANAI.Persistence.Entities.ProcessingTasks;
using DocANAI.Persistence.Entities.Users;
using DocANAI.Persistence.Repositories.Formats;
using DocANAI.Persistence.Repositories.ProcessingTasks;
using DocANAI.Persistence.Repositories.Questions;
using DocANAI.Persistence.Repositories.SourceDocuments;
using DocANAI.Persistence.ValueObjects;
using MassTransit;
using NSubstitute;

namespace DocANAI.Api.Tests.UnitTests.Tasks;

public class StartTaskCommandHandlerTests
{
    [Test]
    public async Task start_rejects_report_format_without_output_role()
    {
        var userId = IdOf<User>.New();
        var task = ProcessingTask.Create(IdOf<ProcessingTask>.New(), userId, IdOf<AIModel>.New(), IdOf<Priority>.New());

        var tasksRepository = Substitute.For<IProcessingTasksRepository>();
        tasksRepository.GetByIdAsync(task.Id, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Maybe<ProcessingTask>.From(task)));

        var documentsRepository = Substitute.For<ISourceDocumentsRepository>();
        documentsRepository.GetByTaskIdAsync(task.Id, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new List<SourceDocument>
            {
                SourceDocument.Create(IdOf<SourceDocument>.New(), userId, task.Id, ".txt", "doc.txt", "documents/doc.txt", 1)
            }));

        var questionsRepository = Substitute.For<IQuestionsRepository>();
        questionsRepository.GetByTaskIdAsync(task.Id, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new List<Question>
            {
                Question.Create(IdOf<Question>.New(), task.Id, null, 1, "Question?")
            }));

        var formatsRepository = Substitute.For<IFormatsRepository>();
        formatsRepository.GetByRoleAsync(FileRoles.Output, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new List<Format>
            {
                Format.Create(".xlsx", 10, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", FileRoles.Output),
                Format.Create(".docx", 10, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", FileRoles.InputOutput)
            }));

        var publishEndpoint = Substitute.For<IPublishEndpoint>();

        var handler = new StartTaskCommandHandler(
            tasksRepository, documentsRepository, questionsRepository, formatsRepository, publishEndpoint);

        var result = await handler.Handle(new StartTaskCommand(task.Id, userId, ".pdf"), CancellationToken.None);

        Assert.That(result.IsFailure, Is.True);
        await publishEndpoint.DidNotReceive().Publish(Arg.Any<ProcessTaskMessage>(), Arg.Any<CancellationToken>());
    }
}