using CSharpFunctionalExtensions;
using DocANAI.Contracts.Messages;
using DocANAI.Persistence.Entities.Formats;
using DocANAI.Persistence.Repositories.Formats;
using DocANAI.Persistence.Repositories.ProcessingTasks;
using DocANAI.Persistence.Repositories.Questions;
using DocANAI.Persistence.Repositories.SourceDocuments;
using MassTransit;
using MediatR;

using TaskStatusEnum = DocANAI.Persistence.Entities.ProcessingTasks.TaskStatus;

namespace DocANAI.Api.Features.Tasks.StartTask;

internal sealed class StartTaskCommandHandler(
    IProcessingTasksRepository processingTasksRepository,
    ISourceDocumentsRepository sourceDocumentsRepository,
    IQuestionsRepository questionsRepository,
    IFormatsRepository formatsRepository,
    IPublishEndpoint publishEndpoint)
    : IRequestHandler<StartTaskCommand, Result<StartTaskResponse, string>>
{
    public async Task<Result<StartTaskResponse, string>> Handle(StartTaskCommand command, CancellationToken ct)
    {
        var maybeTask = await processingTasksRepository.GetByIdAsync(command.TaskId, ct);
        if (maybeTask.HasNoValue)
            return Result.Failure<StartTaskResponse, string>("Task not found");

        var task = maybeTask.Value;

        if (task.UserId != command.UserId)
            return Result.Failure<StartTaskResponse, string>("You do not have access to this task");

        if (task.Status != TaskStatusEnum.InQueue)
            return Result.Failure<StartTaskResponse, string>($"Task cannot be started from status '{task.Status}'");

        var sourceDocuments = await sourceDocumentsRepository.GetByTaskIdAsync(command.TaskId, ct);
        if (sourceDocuments.Count == 0)
            return Result.Failure<StartTaskResponse, string>("At least one source document is required");

        var questions = await questionsRepository.GetByTaskIdAsync(command.TaskId, ct);
        if (questions.Count == 0)
            return Result.Failure<StartTaskResponse, string>("At least one question is required");

        var outputFormats = await formatsRepository.GetByRoleAsync(FileRoles.Output, ct);
        var reportFormat = outputFormats.FirstOrDefault(f =>
            string.Equals(f.Extension, command.ReportFormat, StringComparison.OrdinalIgnoreCase));

        if (reportFormat is null)
            return Result.Failure<StartTaskResponse, string>(
                $"Report format '{command.ReportFormat}' is not supported. Supported: {string.Join(", ", outputFormats.Select(f => f.Extension))}");
        
        task.Start();
        
        await processingTasksRepository.UpdateAsync(task, ct);

        await publishEndpoint.Publish(new ProcessTaskMessage(command.TaskId, reportFormat.Extension), ct);

        return Result.Success<StartTaskResponse, string>(
            new StartTaskResponse(command.TaskId, task.Status.ToContract()));
    }
}
