using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.Analytics;
using PedagoAI.Application.Services;
using PedagoAI.Entities.Common;

namespace PedagoAI.WebAPI.Controllers;

[ApiController]
[Route("api/v1/analytics")]
[Authorize]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsAppService _analyticsAppService;

    public AnalyticsController(IAnalyticsAppService analyticsAppService)
    {
        _analyticsAppService = analyticsAppService;
    }

    [HttpGet("classrooms/{classroomId:guid}/dashboard")]
    [Authorize(Roles = AppRoles.Teacher)]
    [ProducesResponseType(typeof(ApiResponse<ClassroomAnalyticsDashboardDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetClassroomDashboard(Guid classroomId, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _analyticsAppService.GetClassroomDashboardAsync(classroomId, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("classrooms/{classroomId:guid}/students/{studentId:guid}/progress")]
    [Authorize(Roles = AppRoles.Teacher)]
    [ProducesResponseType(typeof(ApiResponse<StudentProgressDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStudentProgressForTeacher(
        Guid classroomId,
        Guid studentId,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _analyticsAppService.GetStudentProgressForTeacherAsync(classroomId, studentId, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("my-progress")]
    [Authorize(Roles = AppRoles.Student)]
    [ProducesResponseType(typeof(ApiResponse<StudentProgressDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyProgress(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _analyticsAppService.GetMyProgressAsync(userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("classrooms/{classroomId:guid}/recommendations/generate")]
    [Authorize(Roles = AppRoles.Teacher)]
    [EnableRateLimiting("AiTeacherStudioPolicy")]
    [ProducesResponseType(typeof(ApiResponse<PedagogicalRecommendationDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> GeneratePedagogicalRecommendations(
        Guid classroomId,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _analyticsAppService.GeneratePedagogicalRecommendationsAsync(classroomId, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("classrooms/{classroomId:guid}/recommendations")]
    [Authorize(Roles = AppRoles.Teacher)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<PedagogicalRecommendationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetClassroomRecommendations(
        Guid classroomId,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _analyticsAppService.GetClassroomRecommendationsAsync(classroomId, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPatch("recommendations/{id:guid}/status")]
    [Authorize(Roles = AppRoles.Teacher)]
    [ProducesResponseType(typeof(ApiResponse<PedagogicalRecommendationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateRecommendationStatus(
        Guid id,
        [FromBody] UpdateRecommendationStatusRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _analyticsAppService.UpdateRecommendationStatusAsync(id, userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    private bool TryGetUserId(out Guid userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(value, out userId);
    }
}
