using PedagoAI.Business.Common;

namespace PedagoAI.Business.Services.Admin;

public record AdminUserSummaryModel(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string Role,
    bool IsActive,
    DateTime CreatedAt);

public record AiFeatureBreakdownModel(
    string FeatureType,
    int TotalCalls,
    int SuccessCount,
    int FailureCount,
    int FallbackCount,
    int AverageLatencyMs,
    long TotalInputTokens,
    long TotalOutputTokens);

public record AiUsageLogItemModel(
    Guid Id,
    string FeatureType,
    string PromptTemplateName,
    string PromptTemplateVersion,
    string ModelName,
    int InputTokens,
    int OutputTokens,
    int LatencyMs,
    bool IsSuccess,
    bool IsFallback,
    string? ErrorCode,
    DateTime CreatedAt);

public record AiUsageStatsModel(
    int TotalCalls,
    int SuccessCount,
    int FailureCount,
    int FallbackCount,
    decimal SuccessRatePercentage,
    long TotalInputTokens,
    long TotalOutputTokens,
    int AverageLatencyMs,
    IReadOnlyList<AiFeatureBreakdownModel> BreakdownByFeature,
    IReadOnlyList<AiUsageLogItemModel> RecentLogs);

public record RateLimitPolicyInfoModel(string PolicyName, string Scope, string LimitDescription);

public record AdminSecuritySummaryModel(
    int TotalUsers,
    int ActiveUsers,
    int TeachersCount,
    int StudentsCount,
    int AdminsCount,
    int TotalClassrooms,
    int ActiveClassrooms,
    int TotalLessonPlans,
    int TotalQuizzes,
    int TotalQuizSubmissions,
    int TotalExitTickets,
    int TotalSocraticSessions,
    int TotalAiRequests,
    bool PiiSanitizerActive,
    bool SecurityHeadersActive,
    bool LockoutEnabled,
    int PasswordMinLength,
    IReadOnlyList<RateLimitPolicyInfoModel> RateLimitPolicies);

public interface IAdminBusinessService
{
    Task<BusinessResult<IReadOnlyList<AdminUserSummaryModel>>> GetUsersAsync(
        string? role,
        bool? isActive,
        string? search,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<AdminUserSummaryModel>> UpdateUserStatusAsync(
        Guid targetUserId,
        Guid adminUserId,
        bool isActive,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<AiUsageStatsModel>> GetAiUsageStatsAsync(CancellationToken cancellationToken = default);
    Task<BusinessResult<AdminSecuritySummaryModel>> GetSecuritySummaryAsync(CancellationToken cancellationToken = default);
}
