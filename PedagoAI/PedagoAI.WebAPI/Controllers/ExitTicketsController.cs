using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.Analytics;
using PedagoAI.Application.Services;
using PedagoAI.Entities.Common;

namespace PedagoAI.WebAPI.Controllers;

[ApiController]
[Route("api/v1/exit-tickets")]
[Authorize]
public class ExitTicketsController : ControllerBase
{
    private readonly IAnalyticsAppService _analyticsAppService;

    public ExitTicketsController(IAnalyticsAppService analyticsAppService)
    {
        _analyticsAppService = analyticsAppService;
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Teacher)]
    [ProducesResponseType(typeof(ApiResponse<ExitTicketDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateExitTicket(
        [FromBody] CreateExitTicketRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _analyticsAppService.CreateExitTicketAsync(userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("{id:guid}/publish")]
    [Authorize(Roles = AppRoles.Teacher)]
    [ProducesResponseType(typeof(ApiResponse<ExitTicketDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> PublishExitTicket(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _analyticsAppService.PublishExitTicketAsync(id, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("{id:guid}/close")]
    [Authorize(Roles = AppRoles.Teacher)]
    [ProducesResponseType(typeof(ApiResponse<ExitTicketDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CloseExitTicket(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _analyticsAppService.CloseExitTicketAsync(id, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("classroom/{classroomId:guid}")]
    [Authorize(Roles = $"{AppRoles.Teacher},{AppRoles.Student}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ExitTicketDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetClassroomExitTickets(Guid classroomId, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var result = await _analyticsAppService.GetClassroomExitTicketsAsync(classroomId, userId, role, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = $"{AppRoles.Teacher},{AppRoles.Student}")]
    [ProducesResponseType(typeof(ApiResponse<ExitTicketDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetExitTicketDetail(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var result = await _analyticsAppService.GetExitTicketDetailAsync(id, userId, role, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("{id:guid}/responses")]
    [Authorize(Roles = AppRoles.Student)]
    [ProducesResponseType(typeof(ApiResponse<ExitTicketStudentResponseDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> SubmitExitTicketResponse(
        Guid id,
        [FromBody] SubmitExitTicketRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _analyticsAppService.SubmitExitTicketResponseAsync(id, userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    private bool TryGetUserId(out Guid userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(value, out userId);
    }
}
