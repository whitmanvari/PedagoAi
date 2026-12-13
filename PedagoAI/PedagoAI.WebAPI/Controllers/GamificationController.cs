using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.Gamification;
using PedagoAI.Application.Services;
using PedagoAI.Entities.Common;

namespace PedagoAI.WebAPI.Controllers;

[ApiController]
[Route("api/v1/gamification")]
[Authorize]
public class GamificationController : ControllerBase
{
    private readonly IGamificationAppService _gamificationAppService;

    public GamificationController(IGamificationAppService gamificationAppService)
    {
        _gamificationAppService = gamificationAppService;
    }

    [HttpGet("me")]
    [Authorize(Roles = AppRoles.Student)]
    [ProducesResponseType(typeof(ApiResponse<GamificationProfileDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyProfile(CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _gamificationAppService.GetMyProfileAsync(userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("onboarding")]
    [Authorize(Roles = AppRoles.Student)]
    [ProducesResponseType(typeof(ApiResponse<GamificationActionResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CompleteOnboarding(
        [FromBody] CompleteOnboardingRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _gamificationAppService.CompleteOnboardingAsync(userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("quests/{studentQuestId:guid}/claim")]
    [Authorize(Roles = AppRoles.Student)]
    [ProducesResponseType(typeof(ApiResponse<GamificationActionResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClaimQuest(
        [FromRoute] Guid studentQuestId,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _gamificationAppService.ClaimQuestAsync(userId, studentQuestId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("rewards/{rewardItemId:guid}/unlock")]
    [Authorize(Roles = AppRoles.Student)]
    [ProducesResponseType(typeof(ApiResponse<GamificationActionResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UnlockReward(
        [FromRoute] Guid rewardItemId,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _gamificationAppService.UnlockRewardAsync(userId, rewardItemId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("rewards/{rewardItemId:guid}/equip")]
    [Authorize(Roles = AppRoles.Student)]
    [ProducesResponseType(typeof(ApiResponse<GamificationActionResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> EquipReward(
        [FromRoute] Guid rewardItemId,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _gamificationAppService.EquipRewardAsync(userId, rewardItemId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("classrooms/{classroomId:guid}/leaderboard")]
    [Authorize(Roles = $"{AppRoles.Teacher},{AppRoles.Student}")]
    [ProducesResponseType(typeof(ApiResponse<ClassroomLeaderboardDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetClassroomLeaderboard(
        [FromRoute] Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out var role))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _gamificationAppService.GetClassroomLeaderboardAsync(classroomId, userId, role, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("classrooms/{classroomId:guid}/award-bonus")]
    [Authorize(Roles = AppRoles.Teacher)]
    [ProducesResponseType(typeof(ApiResponse<TeacherBonusResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AwardBonusXp(
        [FromRoute] Guid classroomId,
        [FromBody] AwardBonusXpRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _gamificationAppService.AwardTeacherBonusAsync(classroomId, userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("classrooms/{classroomId:guid}/duels")]
    [Authorize(Roles = $"{AppRoles.Teacher},{AppRoles.Student}")]
    [ProducesResponseType(typeof(ApiResponse<ClassroomDuelArenaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetClassroomDuels(
        [FromRoute] Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out var role))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _gamificationAppService.GetClassroomDuelsAsync(classroomId, userId, role, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("classrooms/{classroomId:guid}/duels")]
    [Authorize(Roles = AppRoles.Student)]
    [ProducesResponseType(typeof(ApiResponse<DuelChallengeDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateDuel(
        [FromRoute] Guid classroomId,
        [FromBody] CreateDuelRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _gamificationAppService.CreateDuelAsync(classroomId, userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("duels/{duelId:guid}/accept")]
    [Authorize(Roles = AppRoles.Student)]
    [ProducesResponseType(typeof(ApiResponse<AcceptDuelResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AcceptDuel(
        [FromRoute] Guid duelId,
        [FromBody] AcceptDuelRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));

        var result = await _gamificationAppService.AcceptDuelAsync(duelId, userId, request, cancellationToken);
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
