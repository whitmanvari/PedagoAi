using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.Assessment;
using PedagoAI.Application.DTOs.TeachingStudio;
using PedagoAI.Application.Services;
using PedagoAI.Entities.Common;

namespace PedagoAI.WebAPI.Controllers;

[ApiController]
[Route("api/v1/quizzes")]
[Authorize]
public class QuizzesController : ControllerBase
{
    private readonly IAssessmentAppService _assessmentAppService;

    public QuizzesController(IAssessmentAppService assessmentAppService)
    {
        _assessmentAppService = assessmentAppService;
    }

    [HttpGet]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> GetMyQuizzes([FromQuery] string? status = null, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _assessmentAppService.GetTeacherQuizzesAsync(userId, status, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("classrooms/{classroomId:guid}")]
    [Authorize(Roles = $"{AppRoles.Teacher},{AppRoles.Student}")]
    public async Task<IActionResult> GetPublishedByClassroom([FromRoute] Guid classroomId, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out var role))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _assessmentAppService.GetPublishedQuizzesByClassroomAsync(classroomId, userId, role, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = $"{AppRoles.Teacher},{AppRoles.Student}")]
    public async Task<IActionResult> GetDetail([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out var role))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _assessmentAppService.GetQuizDetailAsync(id, userId, role, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> Create([FromBody] CreateQuizRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _assessmentAppService.CreateQuizAsync(userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateQuizRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _assessmentAppService.UpdateQuizAsync(id, userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _assessmentAppService.DeleteQuizAsync(id, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("{id:guid}/approve")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> Approve([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _assessmentAppService.ApproveQuizAsync(id, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("{id:guid}/publish")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> Publish([FromRoute] Guid id, [FromBody] PublishContentRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _assessmentAppService.PublishQuizAsync(id, userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("{id:guid}/submit")]
    [Authorize(Roles = AppRoles.Student)]
    public async Task<IActionResult> Submit([FromRoute] Guid id, [FromBody] SubmitQuizRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _assessmentAppService.SubmitQuizAsync(id, userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("{id:guid}/my-submission")]
    [Authorize(Roles = AppRoles.Student)]
    public async Task<IActionResult> GetMySubmission([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _assessmentAppService.GetMySubmissionAsync(id, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("{id:guid}/submissions")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> GetSubmissions([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _assessmentAppService.GetQuizSubmissionsAsync(id, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("submissions/{submissionId:guid}")]
    [Authorize(Roles = $"{AppRoles.Teacher},{AppRoles.Student}")]
    public async Task<IActionResult> GetSubmissionDetail([FromRoute] Guid submissionId, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out var role))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _assessmentAppService.GetSubmissionDetailAsync(submissionId, userId, role, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("submissions/{submissionId:guid}/review")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> ReviewSubmission(
        [FromRoute] Guid submissionId,
        [FromBody] ReviewSubmissionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _assessmentAppService.ReviewSubmissionAsync(submissionId, userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("misconceptions/{analysisId:guid}/approve")]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<IActionResult> ApproveMisconception([FromRoute] Guid analysisId, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _assessmentAppService.ApproveMisconceptionAnalysisAsync(analysisId, userId, cancellationToken);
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
