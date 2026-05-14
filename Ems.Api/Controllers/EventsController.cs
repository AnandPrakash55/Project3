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
public sealed class EventsController(IEventService events) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PagedResultDto<EventSummaryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await events.GetPagedAsync(page, pageSize, cancellationToken);
        return Ok(ApiResponse<PagedResultDto<EventSummaryDto>>.Ok(result));
    }

    [HttpGet("{eventId:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<EventDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid eventId, CancellationToken cancellationToken)
    {
        var result = await events.GetByIdAsync(eventId, cancellationToken);
        return Ok(ApiResponse<EventDetailDto>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<EventDetailDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateEventRequest request, CancellationToken cancellationToken)
    {
        var created = await events.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { eventId = created.EventId, version = "1.0" }, ApiResponse<EventDetailDto>.Ok(created));
    }

    [HttpPut("{eventId:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid eventId, [FromBody] UpdateEventRequest request, CancellationToken cancellationToken)
    {
        await events.UpdateAsync(eventId, request, cancellationToken);
        return Ok(ApiResponse<string>.Ok(string.Empty, "Event updated."));
    }

    [HttpDelete("{eventId:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(Guid eventId, CancellationToken cancellationToken)
    {
        await events.DeleteAsync(eventId, cancellationToken);
        return Ok(ApiResponse<string>.Ok(string.Empty, "Event deleted."));
    }
}
