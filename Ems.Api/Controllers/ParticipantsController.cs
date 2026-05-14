using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Asp.Versioning;
using EMS.Application.Contracts.Services;
using EMS.Application.Infrastructure;
using EMS.Application.Infrastructure.Exceptions;
using EMS.Application.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMS.WebAPI.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(Roles = "Participant")]
public sealed class ParticipantsController(IParticipantService participants) : ControllerBase
{
    [HttpPost("registrations")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status201Created)]
    public async Task<IActionResult> RegisterForEvent([FromBody] RegisterForEventRequest request, CancellationToken cancellationToken)
    {
        var email = RequireParticipantEmail();
        await participants.RegisterForEventAsync(email, request, cancellationToken);
        return CreatedAtAction(nameof(GetMyEvents), new { version = "1.0" }, ApiResponse<string>.Ok(string.Empty, "Registered for event."));
    }

    [HttpGet("my-events")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<RegisteredEventDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyEvents(CancellationToken cancellationToken)
    {
        var email = RequireParticipantEmail();
        var list = await participants.GetRegisteredEventsAsync(email, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<RegisteredEventDto>>.Ok(list));
    }

    [HttpPut("attendance")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkAttendance([FromBody] MarkAttendanceRequest request, CancellationToken cancellationToken)
    {
        var email = RequireParticipantEmail();
        await participants.MarkAttendanceAsync(email, request, cancellationToken);
        return Ok(ApiResponse<string>.Ok(string.Empty, "Attendance updated."));
    }

    private string RequireParticipantEmail()
    {
        var email = User.FindFirstValue(ClaimTypes.Email)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (string.IsNullOrWhiteSpace(email))
            throw new ForbiddenException("Missing user identity.");
        return email;
    }
}
