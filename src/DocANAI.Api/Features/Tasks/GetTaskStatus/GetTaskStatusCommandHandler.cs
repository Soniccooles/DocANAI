using CSharpFunctionalExtensions;
using DocANAI.Contracts.DTOs.Tasks;
using DocANAI.Persistence.Repositories.ProcessingTasks;
using DocANAI.Persistence.Repositories.Reports;
using MediatR;

namespace DocANAI.Api.Features.Tasks.GetTaskStatus;

internal sealed class GetTaskStatusCommandHandler(
    IProcessingTasksRepository processingTasksRepository,
    IReportsRepository reportsRepository)
    : IRequestHandler<GetTaskStatusCommand, Result<GetTaskStatusResponse, string>>
{
    public async Task<Result<GetTaskStatusResponse, string>> Handle(GetTaskStatusCommand command, CancellationToken ct)
    {
        var maybeTask = await processingTasksRepository.GetByIdAsync(command.TaskId, ct);
        if (maybeTask.HasNoValue)
            return Result.Failure<GetTaskStatusResponse, string>("Task not found");

        var task = maybeTask.Value;
        if (task.UserId != command.UserId)
            return Result.Failure<GetTaskStatusResponse, string>("Access denied");

        var maybeReport = await reportsRepository.GetByTaskIdAsync(command.TaskId, ct);
        var objectName = maybeReport.HasValue ? maybeReport.Value.FilePath : string.Empty;

        return new GetTaskStatusResponse(
            command.TaskId,
            objectName,
            task.Status.ToContract()
        );
    }
}