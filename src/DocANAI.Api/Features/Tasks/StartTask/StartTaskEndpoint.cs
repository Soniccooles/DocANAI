using System.Security.Claims;
using DocANAI.Contracts.DTOs;
using DocANAI.Persistence.Entities.ProcessingTasks;
using DocANAI.Persistence.Entities.Users;
using DocANAI.Persistence.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocANAI.Api.Features.Tasks.StartTask;

[Authorize]
[ApiController]
[Route("api/v1/tasks")]
[Tags("Tasks")]
public sealed class StartTaskEndpoint(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Starts task processing: updates status and publishes a message to RabbitMQ.
    /// </summary>
    [HttpPost("{taskId:guid}/start")]
    [ProducesResponseType(typeof(StartTaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Start([FromRoute] Guid taskId, [FromQuery] string reportFormat = ".xlsx", CancellationToken ct = default)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userGuid))
        {
            return Unauthorized(new { Error = "User is not authorized" });
        }

        var command = new StartTaskCommand(
            IdOf<ProcessingTask>.From(taskId),
            IdOf<User>.From(userGuid),
            reportFormat);

        var result = await mediator.Send(command, ct);

        return result.IsSuccess
            ? Ok(result.Value)
            : BadRequest(new { result.Error });
    }
}
