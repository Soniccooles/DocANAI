namespace DocANAI.Contracts.Messages;

public record ProcessTaskMessage(Guid TaskId, string? ReportFormat = null);
