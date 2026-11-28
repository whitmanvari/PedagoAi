using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.Assessment;
using PedagoAI.Application.DTOs.TeachingStudio;
using PedagoAI.Application.Services;
using PedagoAI.Entities.Common;

namespace PedagoAI.WebAPI.Controllers;

[ApiController]
[Route("api/v1/ai")]
[Authorize(Roles = AppRoles.Teacher)]
[EnableRateLimiting("AiTeacherStudioPolicy")]
public class AiController : ControllerBase
{
    private readonly ITeachingStudioAppService _studioAppService;
    private readonly IAssessmentAppService _assessmentAppService;

    public AiController(
        ITeachingStudioAppService studioAppService,
        IAssessmentAppService assessmentAppService)
    {
        _studioAppService = studioAppService;
        _assessmentAppService = assessmentAppService;
    }

    [HttpPost("lesson-plan")]
    [ProducesResponseType(typeof(ApiResponse<LessonPlanDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> GenerateLessonPlan(
        [FromBody] GenerateLessonPlanRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.GenerateLessonPlanAsync(userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("teaching-methods")]
    [ProducesResponseType(typeof(ApiResponse<TeachingMethodsResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> RecommendTeachingMethods(
        [FromBody] RecommendTeachingMethodsRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.RecommendTeachingMethodsAsync(userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("activity")]
    [ProducesResponseType(typeof(ApiResponse<ActivityDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> GenerateActivity(
        [FromBody] GenerateActivityRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.GenerateActivityAsync(userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("material")]
    [ProducesResponseType(typeof(ApiResponse<LearningMaterialDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> GenerateMaterial(
        [FromBody] GenerateMaterialRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _studioAppService.GenerateMaterialAsync(userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("quiz")]
    [ProducesResponseType(typeof(ApiResponse<QuizDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> GenerateQuiz(
        [FromBody] GenerateQuizRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _assessmentAppService.GenerateQuizAsync(userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("misconception-analysis")]
    [ProducesResponseType(typeof(ApiResponse<MisconceptionAnalysisDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> AnalyzeMisconceptions(
        [FromBody] MisconceptionAnalysisRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _assessmentAppService.AnalyzeMisconceptionsAsync(userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    private bool TryGetUserId(out Guid userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(value, out userId);
    }
}
