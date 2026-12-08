namespace DocANAI.Worker.Infrastructure.Messaging;

public sealed class MessageRetrySettings
{
    public const string SectionName = "MessageRetry";

    public int[] IntervalsSeconds { get; set; } = [];
}