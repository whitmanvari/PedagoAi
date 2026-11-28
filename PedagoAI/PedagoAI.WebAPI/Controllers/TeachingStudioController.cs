using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.TeachingStudio;
using PedagoAI.Application.Services;
using PedagoAI.Entities.Common;

namespace PedagoAI.WebAPI.Controllers;

[ApiController]
[Route("api/v1/studio")]
[Authorize]
public class TeachingStudioController : ControllerBase
{
    private readonly ITeachingStudioAppService _studioAppService;

    public TeachingStudioController(ITeachingStudioAppService studioAppService)
    {
        _studioAppService = studioAppService;
    }

    [HttpGet("lesson-plans")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> GetLessonPlans([FromQuery] string? status = null, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.GetLessonPlansAsync(userId, status, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("lesson-plans/{id:guid}")]
    [Authorize(Roles = $"{AppRoles.Teacher},{AppRoles.Student}")]
    public async Task<IActionResult> GetLessonPlanDetail([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out var role))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.GetLessonPlanDetailAsync(id, userId, role, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("lesson-plans")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> CreateLessonPlan([FromBody] CreateLessonPlanRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.CreateLessonPlanAsync(userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPut("lesson-plans/{id:guid}")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> UpdateLessonPlan([FromRoute] Guid id, [FromBody] UpdateLessonPlanRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.UpdateLessonPlanAsync(id, userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpDelete("lesson-plans/{id:guid}")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> DeleteLessonPlan([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.DeleteLessonPlanAsync(id, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("lesson-plans/{id:guid}/approve")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> ApproveLessonPlan([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.ApproveLessonPlanAsync(id, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("lesson-plans/{id:guid}/publish")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> PublishLessonPlan([FromRoute] Guid id, [FromBody] PublishContentRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.PublishLessonPlanAsync(id, userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("activities")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> GetActivities([FromQuery] string? status = null, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.GetActivitiesAsync(userId, status, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("activities/{id:guid}")]
    [Authorize(Roles = $"{AppRoles.Teacher},{AppRoles.Student}")]
    public async Task<IActionResult> GetActivityDetail([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out var role))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.GetActivityDetailAsync(id, userId, role, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("activities")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> CreateActivity([FromBody] CreateActivityRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.CreateActivityAsync(userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPut("activities/{id:guid}")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> UpdateActivity([FromRoute] Guid id, [FromBody] UpdateActivityRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.UpdateActivityAsync(id, userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpDelete("activities/{id:guid}")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> DeleteActivity([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.DeleteActivityAsync(id, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("activities/{id:guid}/approve")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> ApproveActivity([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.ApproveActivityAsync(id, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("activities/{id:guid}/publish")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> PublishActivity([FromRoute] Guid id, [FromBody] PublishContentRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.PublishActivityAsync(id, userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("materials")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> GetMaterials([FromQuery] string? status = null, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.GetMaterialsAsync(userId, status, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("materials/{id:guid}")]
    [Authorize(Roles = $"{AppRoles.Teacher},{AppRoles.Student}")]
    public async Task<IActionResult> GetMaterialDetail([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out var role))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.GetMaterialDetailAsync(id, userId, role, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("materials")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> CreateMaterial([FromBody] CreateMaterialRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.CreateMaterialAsync(userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPut("materials/{id:guid}")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> UpdateMaterial([FromRoute] Guid id, [FromBody] UpdateMaterialRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.UpdateMaterialAsync(id, userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpDelete("materials/{id:guid}")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> DeleteMaterial([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.DeleteMaterialAsync(id, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("materials/{id:guid}/approve")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> ApproveMaterial([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.ApproveMaterialAsync(id, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("materials/{id:guid}/publish")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> PublishMaterial([FromRoute] Guid id, [FromBody] PublishContentRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.PublishMaterialAsync(id, userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("classrooms/{classroomId:guid}/published")]
    [Authorize(Roles = $"{AppRoles.Teacher},{AppRoles.Student}")]
    public async Task<IActionResult> GetPublishedByClassroom([FromRoute] Guid classroomId, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out var role))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.GetPublishedByClassroomAsync(classroomId, userId, role, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    private bool TryGetCurrentUser(out Guid userId, out string role)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
                          ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        return Guid.TryParse(userIdValue, out userId) && !string.IsNullOrWhiteSpace(role);
    }
}
