using DocANAI.Contracts.DTOs.Tasks;

namespace DocANAI.Api.Features.Tasks.StartTask;

public sealed record StartTaskResponse(Guid TaskId, ProcessingTaskStatus Status);
