using DocANAI.Contracts.DTOs;
using DocANAI.Contracts.DTOs.Formats;
using DocANAI.Persistence.Entities.Formats;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocANAI.Api.Features.Formats.GetFormats;

/// <summary>
/// Returns file formats supported by the service.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/formats")]
[Tags("Formats")]
public sealed class GetFormatsEndpoint(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Lists formats, optionally filtered by role.
    /// </summary>
    /// <param name="role">Specify role to filter by. All formats if omitted</param>
    /// <param name="ct">Cancellation token</param>
    [HttpGet]
    [ProducesResponseType(typeof(List<FormatDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get([FromQuery] FileRoles? role = null, CancellationToken ct = default)
    {
        if (role is not null && (role == FileRoles.None || !Enum.IsDefined(role.Value))) 
            return BadRequest(new { Error = "Unknown file role" });
        
        var result = await mediator.Send(new GetFormatsQuery(role), ct);

        return result.IsSuccess
            ? Ok(result.Value)
            : BadRequest(new { result.Error });
    }
}