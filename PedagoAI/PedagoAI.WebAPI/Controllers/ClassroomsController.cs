using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.Classrooms;
using PedagoAI.Application.Services;
using PedagoAI.Entities.Common;

namespace PedagoAI.WebAPI.Controllers;

[ApiController]
[Route("api/v1/classrooms")]
[Authorize]
public class ClassroomsController : ControllerBase
{
    private readonly IClassroomAppService _classroomAppService;

    public ClassroomsController(IClassroomAppService classroomAppService)
    {
        _classroomAppService = classroomAppService;
    }

    [HttpGet]
    [Authorize(Roles = $"{AppRoles.Teacher},{AppRoles.Student}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ClassroomSummaryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyClassrooms(
        [FromQuery] bool includeArchived = false,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out var role))
        {
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));
        }

        var result = await _classroomAppService.GetMyClassroomsAsync(userId, role, includeArchived, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Teacher)]
    [ProducesResponseType(typeof(ApiResponse<ClassroomDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<ClassroomDetailDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateClassroomRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
        {
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));
        }

        var result = await _classroomAppService.CreateAsync(userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("{classroomId:guid}")]
    [Authorize(Roles = $"{AppRoles.Teacher},{AppRoles.Student}")]
    [ProducesResponseType(typeof(ApiResponse<ClassroomDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDetail(
        [FromRoute] Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out var role))
        {
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));
        }

        var result = await _classroomAppService.GetDetailAsync(classroomId, userId, role, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPut("{classroomId:guid}")]
    [Authorize(Roles = AppRoles.Teacher)]
    [ProducesResponseType(typeof(ApiResponse<ClassroomDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] Guid classroomId,
        [FromBody] UpdateClassroomRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
        {
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));
        }

        var result = await _classroomAppService.UpdateAsync(classroomId, userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpDelete("{classroomId:guid}")]
    [Authorize(Roles = AppRoles.Teacher)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Archive(
        [FromRoute] Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
        {
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));
        }

        var result = await _classroomAppService.ArchiveAsync(classroomId, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("{classroomId:guid}/regenerate-join-code")]
    [Authorize(Roles = AppRoles.Teacher)]
    [ProducesResponseType(typeof(ApiResponse<RegenerateJoinCodeResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RegenerateJoinCode(
        [FromRoute] Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
        {
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));
        }

        var result = await _classroomAppService.RegenerateJoinCodeAsync(classroomId, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost("join")]
    [Authorize(Roles = AppRoles.Student)]
    [ProducesResponseType(typeof(ApiResponse<ClassroomSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Join(
        [FromBody] JoinClassroomRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
        {
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));
        }

        var result = await _classroomAppService.JoinByCodeAsync(userId, request, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("{classroomId:guid}/students")]
    [Authorize(Roles = AppRoles.Teacher)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ClassroomStudentDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStudents(
        [FromRoute] Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
        {
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));
        }

        var result = await _classroomAppService.GetStudentsAsync(classroomId, userId, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpDelete("{classroomId:guid}/students/{studentId:guid}")]
    [Authorize(Roles = AppRoles.Teacher)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveStudent(
        [FromRoute] Guid classroomId,
        [FromRoute] Guid studentId,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
        {
            return Unauthorized(ApiResponse<object>.Fail("UNAUTHORIZED", "Geçersiz kimlik bilgisi."));
        }

        var result = await _classroomAppService.RemoveStudentAsync(classroomId, studentId, userId, cancellationToken);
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
