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
public sealed class SpeakersController(ISpeakerService speakers) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<SpeakerDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var list = await speakers.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<SpeakerDto>>.Ok(list));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<SpeakerDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateSpeakerRequest request, CancellationToken cancellationToken)
    {
        var created = await speakers.AddAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { version = "1.0" }, ApiResponse<SpeakerDto>.Ok(created));
    }

    [HttpDelete("{speakerId:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(Guid speakerId, CancellationToken cancellationToken)
    {
        await speakers.DeleteAsync(speakerId, cancellationToken);
        return Ok(ApiResponse<string>.Ok(string.Empty, "Speaker deleted."));
    }
}
