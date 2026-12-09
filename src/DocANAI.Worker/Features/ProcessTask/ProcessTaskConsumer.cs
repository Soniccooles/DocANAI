using DocANAI.Contracts.Messages;
using DocANAI.Persistence.Entities.ProcessingTasks;
using DocANAI.Persistence.ValueObjects;
using DocANAI.Worker.Infrastructure.Messaging;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Options;

namespace DocANAI.Worker.Features.ProcessTask;

public sealed class ProcessTaskConsumer(
    IMediator mediator,
    IOptions<MessageRetrySettings> retryOptions,
    ILogger<ProcessTaskConsumer> logger) : IConsumer<ProcessTaskMessage>
{
    private const string DefaultReportFormat = ".xlsx";
    public async Task Consume(ConsumeContext<ProcessTaskMessage> context)
    {
        logger.LogInformation(
            "Received ProcessTaskMessage for task {TaskId}",
            context.Message.TaskId);

        var taskId = IdOf<ProcessingTask>.From(context.Message.TaskId);
        var isLastAttempt = context.GetRetryAttempt() >= retryOptions.Value.IntervalsSeconds.Length;

        await mediator.Send(
            new ProcessTaskCommand(taskId, context.Message.ReportFormat ?? DefaultReportFormat, isLastAttempt),
            context.CancellationToken);
    }
}
