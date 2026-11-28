using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.Admin;
using PedagoAI.Business.Services.Admin;

namespace PedagoAI.Application.Services;

public interface IAdminAppService
{
    Task<ApplicationResult<IReadOnlyList<AdminUserSummaryDto>>> GetUsersAsync(string? role, bool? isActive, string? search, CancellationToken cancellationToken = default);
    Task<ApplicationResult<AdminUserSummaryDto>> UpdateUserStatusAsync(Guid targetUserId, Guid adminUserId, UpdateUserStatusRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<AiUsageStatsDto>> GetAiUsageStatsAsync(CancellationToken cancellationToken = default);
    Task<ApplicationResult<AdminSecuritySummaryDto>> GetSecuritySummaryAsync(CancellationToken cancellationToken = default);
}

public class AdminAppService : IAdminAppService
{
    private readonly IAdminBusinessService _businessService;

    public AdminAppService(IAdminBusinessService businessService)
    {
        _businessService = businessService;
    }

    public async Task<ApplicationResult<IReadOnlyList<AdminUserSummaryDto>>> GetUsersAsync(
        string? role,
        bool? isActive,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetUsersAsync(role, isActive, search, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<IReadOnlyList<AdminUserSummaryDto>>(
                result.StatusCode,
                ApiResponse<IReadOnlyList<AdminUserSummaryDto>>.Fail(result.ErrorCode ?? "ERROR", result.Message ?? "Kullanıcılar alınamadı."));
        }

        var dtos = result.Data.Select(MapUser).ToList();
        return new ApplicationResult<IReadOnlyList<AdminUserSummaryDto>>(200, ApiResponse<IReadOnlyList<AdminUserSummaryDto>>.Ok(dtos));
    }

    public async Task<ApplicationResult<AdminUserSummaryDto>> UpdateUserStatusAsync(
        Guid targetUserId,
        Guid adminUserId,
        UpdateUserStatusRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.UpdateUserStatusAsync(targetUserId, adminUserId, request.IsActive, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<AdminUserSummaryDto>(
                result.StatusCode,
                ApiResponse<AdminUserSummaryDto>.Fail(result.ErrorCode ?? "ERROR", result.Message ?? "Kullanıcı durumu güncellenemedi."));
        }

        return new ApplicationResult<AdminUserSummaryDto>(
            200,
            ApiResponse<AdminUserSummaryDto>.Ok(MapUser(result.Data), result.Message));
    }

    public async Task<ApplicationResult<AiUsageStatsDto>> GetAiUsageStatsAsync(CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetAiUsageStatsAsync(cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<AiUsageStatsDto>(
                result.StatusCode,
                ApiResponse<AiUsageStatsDto>.Fail(result.ErrorCode ?? "ERROR", result.Message ?? "AI kullanım metrikleri alınamadı."));
        }

        var m = result.Data;
        var dto = new AiUsageStatsDto
        {
            TotalCalls = m.TotalCalls,
            SuccessCount = m.SuccessCount,
            FailureCount = m.FailureCount,
            FallbackCount = m.FallbackCount,
            SuccessRatePercentage = m.SuccessRatePercentage,
            TotalInputTokens = m.TotalInputTokens,
            TotalOutputTokens = m.TotalOutputTokens,
            AverageLatencyMs = m.AverageLatencyMs,
            BreakdownByFeature = m.BreakdownByFeature.Select(b => new AiFeatureBreakdownDto
            {
                FeatureType = b.FeatureType,
                TotalCalls = b.TotalCalls,
                SuccessCount = b.SuccessCount,
                FailureCount = b.FailureCount,
                FallbackCount = b.FallbackCount,
                AverageLatencyMs = b.AverageLatencyMs,
                TotalInputTokens = b.TotalInputTokens,
                TotalOutputTokens = b.TotalOutputTokens
            }).ToList(),
            RecentLogs = m.RecentLogs.Select(l => new AiUsageLogItemDto
            {
                Id = l.Id,
                FeatureType = l.FeatureType,
                PromptTemplateName = l.PromptTemplateName,
                PromptTemplateVersion = l.PromptTemplateVersion,
                ModelName = l.ModelName,
                InputTokens = l.InputTokens,
                OutputTokens = l.OutputTokens,
                LatencyMs = l.LatencyMs,
                IsSuccess = l.IsSuccess,
                IsFallback = l.IsFallback,
                ErrorCode = l.ErrorCode,
                CreatedAt = l.CreatedAt
            }).ToList()
        };

        return new ApplicationResult<AiUsageStatsDto>(200, ApiResponse<AiUsageStatsDto>.Ok(dto));
    }

    public async Task<ApplicationResult<AdminSecuritySummaryDto>> GetSecuritySummaryAsync(CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetSecuritySummaryAsync(cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<AdminSecuritySummaryDto>(
                result.StatusCode,
                ApiResponse<AdminSecuritySummaryDto>.Fail(result.ErrorCode ?? "ERROR", result.Message ?? "Güvenlik özeti alınamadı."));
        }

        var m = result.Data;
        var dto = new AdminSecuritySummaryDto
        {
            TotalUsers = m.TotalUsers,
            ActiveUsers = m.ActiveUsers,
            TeachersCount = m.TeachersCount,
            StudentsCount = m.StudentsCount,
            AdminsCount = m.AdminsCount,
            TotalClassrooms = m.TotalClassrooms,
            ActiveClassrooms = m.ActiveClassrooms,
            TotalLessonPlans = m.TotalLessonPlans,
            TotalQuizzes = m.TotalQuizzes,
            TotalQuizSubmissions = m.TotalQuizSubmissions,
            TotalExitTickets = m.TotalExitTickets,
            TotalSocraticSessions = m.TotalSocraticSessions,
            TotalAiRequests = m.TotalAiRequests,
            PiiSanitizerActive = m.PiiSanitizerActive,
            SecurityHeadersActive = m.SecurityHeadersActive,
            LockoutEnabled = m.LockoutEnabled,
            PasswordMinLength = m.PasswordMinLength,
            RateLimitPolicies = m.RateLimitPolicies.Select(p => new RateLimitPolicyInfoDto
            {
                PolicyName = p.PolicyName,
                Scope = p.Scope,
                LimitDescription = p.LimitDescription
            }).ToList()
        };

        return new ApplicationResult<AdminSecuritySummaryDto>(200, ApiResponse<AdminSecuritySummaryDto>.Ok(dto));
    }

    private static AdminUserSummaryDto MapUser(AdminUserSummaryModel m) => new()
    {
        Id = m.Id,
        FirstName = m.FirstName,
        LastName = m.LastName,
        Email = m.Email,
        Role = m.Role,
        IsActive = m.IsActive,
        CreatedAt = m.CreatedAt
    };
}
