using CSharpFunctionalExtensions;
using DocANAI.Api.Features.Questions.AddManualQuestions;
using DocANAI.Persistence.Entities;
using DocANAI.Persistence.Entities.Priorities;
using DocANAI.Persistence.Entities.ProcessingTasks;
using DocANAI.Persistence.Entities.Users;
using DocANAI.Persistence.Repositories.ProcessingTasks;
using DocANAI.Persistence.Repositories.Questions;
using DocANAI.Persistence.ValueObjects;
using NSubstitute;

namespace DocANAI.Api.Tests.UnitTests.Questions;

public class AddManualQuestionsCommandHandlerTests
{
    private const int MaxQuestionLength = 800;

    private IProcessingTasksRepository _tasksRepository = null!;
    private IQuestionsRepository _questionsRepository = null!;
    private IdOf<User> _userId;
    private IdOf<ProcessingTask> _taskId;

    [SetUp]
    public void SetUp()
    {
        _tasksRepository = Substitute.For<IProcessingTasksRepository>();
        _questionsRepository = Substitute.For<IQuestionsRepository>();
        _userId = IdOf<User>.New();

        var task = ProcessingTask.Create(IdOf<ProcessingTask>.New(), _userId, IdOf<AIModel>.New(), IdOf<Priority>.New());
        _taskId = task.Id;

        _tasksRepository.GetByIdAsync(_taskId, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Maybe<ProcessingTask>.From(task)));
    }

    [Test]
    public async Task question_longer_than_limit_is_rejected_and_nothing_saved()
    {
        var command = new AddManualQuestionsCommand(_taskId, _userId,
        [
            new ManualQuestionItemRequest(1, "  " + new string('а', MaxQuestionLength) + "  "),
            new ManualQuestionItemRequest(2, new string('а', MaxQuestionLength + 1))
        ]);

        var result = await new AddManualQuestionsCommandHandler(_tasksRepository, _questionsRepository)
            .Handle(command, CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error, Does.EndWith("Too long: 2"));
        });
        await _questionsRepository.DidNotReceive()
            .AddRangeAsync(Arg.Any<IEnumerable<Question>>(), Arg.Any<CancellationToken>());
    }
}
