using Asp.Versioning;
using EMS.Application.Contracts.Services;
using EMS.Application.Infrastructure;
using EMS.Application.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMS.WebAPI.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class SessionsController(ISessionService sessions) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<SessionDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateSessionRequest request, CancellationToken cancellationToken)
    {
        var created = await sessions.AddAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetByEvent), new { eventId = created.EventId, version = "1.0" }, ApiResponse<SessionDto>.Ok(created));
    }

    [HttpPut("{sessionId:guid}/speaker")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<SessionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AssignSpeaker(Guid sessionId, [FromBody] AssignSpeakerRequest request, CancellationToken cancellationToken)
    {
        var updated = await sessions.AssignSpeakerAsync(sessionId, request, cancellationToken);
        return Ok(ApiResponse<SessionDto>.Ok(updated));
    }

    [HttpGet("by-event/{eventId:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PagedResultDto<SessionDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByEvent(Guid eventId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await sessions.GetByEventPagedAsync(eventId, page, pageSize, cancellationToken);
        return Ok(ApiResponse<PagedResultDto<SessionDto>>.Ok(result));
    }
}
