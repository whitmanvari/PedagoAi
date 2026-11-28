namespace PedagoAI.Application.DTOs.Admin;

public class UpdateUserStatusRequestDto
{
    public bool IsActive { get; set; }
}

public class AdminUserSummaryDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AiFeatureBreakdownDto
{
    public string FeatureType { get; set; } = string.Empty;
    public int TotalCalls { get; set; }
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
    public int FallbackCount { get; set; }
    public int AverageLatencyMs { get; set; }
    public long TotalInputTokens { get; set; }
    public long TotalOutputTokens { get; set; }
}

public class AiUsageLogItemDto
{
    public Guid Id { get; set; }
    public string FeatureType { get; set; } = string.Empty;
    public string PromptTemplateName { get; set; } = string.Empty;
    public string PromptTemplateVersion { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public int LatencyMs { get; set; }
    public bool IsSuccess { get; set; }
    public bool IsFallback { get; set; }
    public string? ErrorCode { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AiUsageStatsDto
{
    public int TotalCalls { get; set; }
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
    public int FallbackCount { get; set; }
    public decimal SuccessRatePercentage { get; set; }
    public long TotalInputTokens { get; set; }
    public long TotalOutputTokens { get; set; }
    public int AverageLatencyMs { get; set; }
    public List<AiFeatureBreakdownDto> BreakdownByFeature { get; set; } = new();
    public List<AiUsageLogItemDto> RecentLogs { get; set; } = new();
}

public class RateLimitPolicyInfoDto
{
    public string PolicyName { get; set; } = string.Empty;
    public string Scope { get; set; } = string.Empty;
    public string LimitDescription { get; set; } = string.Empty;
}

public class AdminSecuritySummaryDto
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int TeachersCount { get; set; }
    public int StudentsCount { get; set; }
    public int AdminsCount { get; set; }
    public int TotalClassrooms { get; set; }
    public int ActiveClassrooms { get; set; }
    public int TotalLessonPlans { get; set; }
    public int TotalQuizzes { get; set; }
    public int TotalQuizSubmissions { get; set; }
    public int TotalExitTickets { get; set; }
    public int TotalSocraticSessions { get; set; }
    public int TotalAiRequests { get; set; }
    public bool PiiSanitizerActive { get; set; }
    public bool SecurityHeadersActive { get; set; }
    public bool LockoutEnabled { get; set; }
    public int PasswordMinLength { get; set; }
    public List<RateLimitPolicyInfoDto> RateLimitPolicies { get; set; } = new();
}
