using DocANAI.Contracts.DTOs.Tasks;

namespace DocANAI.Api.Features.Tasks.CreateTask;

public sealed record CreateTaskResponse(
    Guid TaskId,
    Guid ModelId,
    ProcessingTaskStatus Status,
    string OllamaModelName);
