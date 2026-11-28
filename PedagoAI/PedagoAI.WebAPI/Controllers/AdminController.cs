using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.Admin;
using PedagoAI.Application.Services;
using PedagoAI.Entities.Common;

namespace PedagoAI.WebAPI.Controllers;

[ApiController]
[Route("api/v1/admin")]
[Authorize(Roles = AppRoles.Admin)]
public class AdminController : ControllerBase
{
    private readonly IAdminAppService _adminAppService;

    public AdminController(IAdminAppService adminAppService)
    {
        _adminAppService = adminAppService;
    }

    [HttpGet("users")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<AdminUserSummaryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUsers(
        [FromQuery] string? role,
        [FromQuery] bool? isActive,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var result = await _adminAppService.GetUsersAsync(role, isActive, search, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPatch("users/{userId:guid}/status")]
    [ProducesResponseType(typeof(ApiResponse<AdminUserSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateUserStatus(
        Guid userId,
        [FromBody] UpdateUserStatusRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var adminUserId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _adminAppService.UpdateUserStatusAsync(userId, adminUserId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("ai-usage")]
    [ProducesResponseType(typeof(ApiResponse<AiUsageStatsDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAiUsage(CancellationToken cancellationToken)
    {
        var result = await _adminAppService.GetAiUsageStatsAsync(cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("security-summary")]
    [ProducesResponseType(typeof(ApiResponse<AdminSecuritySummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSecuritySummary(CancellationToken cancellationToken)
    {
        var result = await _adminAppService.GetSecuritySummaryAsync(cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    private bool TryGetUserId(out Guid userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(value, out userId);
    }
}
