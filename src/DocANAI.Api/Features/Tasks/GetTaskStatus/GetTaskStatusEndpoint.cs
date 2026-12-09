using System.Security.Claims;
using DocANAI.Contracts.DTOs;
using DocANAI.Contracts.DTOs.Tasks;
using DocANAI.Persistence.Entities.ProcessingTasks;
using DocANAI.Persistence.Entities.Users;
using DocANAI.Persistence.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocANAI.Api.Features.Tasks.GetTaskStatus;

[Authorize]
[ApiController]
[Route("api/v1/tasks")]
[Tags("Tasks")]
public sealed class GetTaskStatusEndpoint(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Gets the processing status of a task.
    /// </summary>
    /// <param name="taskId">Task identifier</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Task identifier, report object name and status: InQueue, Processing, Done or Failed. Done and Failed are final</returns>
    /// <response code="200">Status returned</response>
    /// <response code="400">Invalid request</response>
    /// <response code="401">User not authenticated</response>
    /// <response code="404">Task not found</response>
    /// <response code="500">Unexpected server error</response>
    [HttpGet("{taskId:guid}/status")]
    [ProducesResponseType(typeof(GetTaskStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetStatus([FromRoute] Guid taskId, CancellationToken ct)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userGuid))
            return Unauthorized(new ErrorResponse("User is not authorized"));

        var query = new GetTaskStatusCommand(
            IdOf<ProcessingTask>.From(taskId),
            IdOf<User>.From(userGuid));

        var result = await mediator.Send(query, ct);
        return result.IsSuccess
            ? Ok(result.Value)
            : NotFound(new ErrorResponse(result.Error));
    }
}
