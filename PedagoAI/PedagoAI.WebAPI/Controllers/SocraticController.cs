using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.Socratic;
using PedagoAI.Application.Services;
using PedagoAI.Entities.Common;

namespace PedagoAI.WebAPI.Controllers;

[ApiController]
[Route("api/v1/socratic")]
[Authorize]
public class SocraticController : ControllerBase
{
    private readonly ISocraticAppService _socraticAppService;

    public SocraticController(ISocraticAppService socraticAppService)
    {
        _socraticAppService = socraticAppService;
    }

    [HttpPost("sessions")]
    [Authorize(Roles = AppRoles.Student)]
    [EnableRateLimiting("AiSocraticStudentPolicy")]
    [ProducesResponseType(typeof(ApiResponse<SocraticSessionDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> StartSession(
        [FromBody] StartSocraticSessionRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _socraticAppService.StartSessionAsync(userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("sessions")]
    [Authorize(Roles = $"{AppRoles.Student},{AppRoles.Teacher}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<SocraticSessionDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSessions(
        [FromQuery] Guid? classroomId,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var result = await _socraticAppService.GetSessionsAsync(userId, role, classroomId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("sessions/{sessionId:guid}")]
    [Authorize(Roles = $"{AppRoles.Student},{AppRoles.Teacher}")]
    [ProducesResponseType(typeof(ApiResponse<SocraticSessionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSessionDetail(Guid sessionId, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var result = await _socraticAppService.GetSessionDetailAsync(sessionId, userId, role, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("sessions/{sessionId:guid}/messages")]
    [Authorize(Roles = AppRoles.Student)]
    [EnableRateLimiting("AiSocraticStudentPolicy")]
    [ProducesResponseType(typeof(ApiResponse<SocraticSessionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SendMessage(
        Guid sessionId,
        [FromBody] SendSocraticMessageRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _socraticAppService.SendMessageAsync(sessionId, userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("sessions/{sessionId:guid}/close")]
    [Authorize(Roles = $"{AppRoles.Student},{AppRoles.Teacher}")]
    [ProducesResponseType(typeof(ApiResponse<SocraticSessionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CloseSession(Guid sessionId, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var result = await _socraticAppService.CloseSessionAsync(sessionId, userId, role, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    private bool TryGetUserId(out Guid userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(value, out userId);
    }
}
