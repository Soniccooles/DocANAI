using DocANAI.Contracts.DTOs.Tasks;
using TaskStatusEnum = DocANAI.Persistence.Entities.ProcessingTasks.TaskStatus;

namespace DocANAI.Api.Features.Tasks;

internal static class TaskStatusMapping
{
    public static ProcessingTaskStatus ToContract(this TaskStatusEnum status) =>
        Enum.Parse<ProcessingTaskStatus>(status.ToString());
}