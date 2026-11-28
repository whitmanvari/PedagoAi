using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PedagoAI.Business.Common;
using PedagoAI.DataAccess.Repositories;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Business.Services.Admin;

public class AdminBusinessService : IAdminBusinessService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAdminRepository _adminRepository;

    public AdminBusinessService(
        UserManager<ApplicationUser> userManager,
        IAdminRepository adminRepository)
    {
        _userManager = userManager;
        _adminRepository = adminRepository;
    }

    public async Task<BusinessResult<IReadOnlyList<AdminUserSummaryModel>>> GetUsersAsync(
        string? role,
        bool? isActive,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var users = await _userManager.Users
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync(cancellationToken);

        var results = new List<AdminUserSummaryModel>();
        var trimmedSearch = search?.Trim();
        var trimmedRole = role?.Trim();

        foreach (var user in users)
        {
            if (isActive.HasValue && user.IsActive != isActive.Value)
                continue;

            var roles = await _userManager.GetRolesAsync(user);
            var primaryRole = roles.FirstOrDefault() ?? AppRoles.Student;

            if (!string.IsNullOrWhiteSpace(trimmedRole)
                && !string.Equals(primaryRole, trimmedRole, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!string.IsNullOrWhiteSpace(trimmedSearch))
            {
                var fullName = $"{user.FirstName} {user.LastName}";
                var email = user.Email ?? string.Empty;
                if (!fullName.Contains(trimmedSearch, StringComparison.OrdinalIgnoreCase)
                    && !email.Contains(trimmedSearch, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
            }

            results.Add(new AdminUserSummaryModel(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email ?? string.Empty,
                primaryRole,
                user.IsActive,
                user.CreatedAt));
        }

        return BusinessResult<IReadOnlyList<AdminUserSummaryModel>>.Success(results);
    }

    public async Task<BusinessResult<AdminUserSummaryModel>> UpdateUserStatusAsync(
        Guid targetUserId,
        Guid adminUserId,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        if (targetUserId == adminUserId && !isActive)
        {
            return BusinessResult<AdminUserSummaryModel>.Failure(
                400,
                "SELF_DEACTIVATION_FORBIDDEN",
                "Kendi yönetici hesabınızı pasife alamazsınız.");
        }

        var user = await _userManager.FindByIdAsync(targetUserId.ToString());
        if (user is null)
            return BusinessResult<AdminUserSummaryModel>.Failure(404, "USER_NOT_FOUND", "Kullanıcı bulunamadı.");

        user.IsActive = isActive;
        user.UpdatedAt = DateTime.UtcNow;

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            return BusinessResult<AdminUserSummaryModel>.Failure(
                500,
                "USER_UPDATE_FAILED",
                "Kullanıcı durumu güncellenemedi.");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var primaryRole = roles.FirstOrDefault() ?? AppRoles.Student;

        return BusinessResult<AdminUserSummaryModel>.Success(
            new AdminUserSummaryModel(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email ?? string.Empty,
                primaryRole,
                user.IsActive,
                user.CreatedAt),
            200,
            isActive ? "Kullanıcı hesabı aktifleştirildi." : "Kullanıcı hesabı pasife alındı.");
    }

    public async Task<BusinessResult<AiUsageStatsModel>> GetAiUsageStatsAsync(CancellationToken cancellationToken = default)
    {
        var logs = await _adminRepository.GetAllAiRequestLogsAsync(cancellationToken);

        var totalCalls = logs.Count;
        var successCount = logs.Count(l => l.IsSuccess);
        var failureCount = totalCalls - successCount;
        var fallbackCount = logs.Count(l => l.IsFallback);
        var successRate = totalCalls > 0
            ? Math.Round((decimal)successCount / totalCalls * 100m, 1)
            : 0m;
        var totalInput = logs.Sum(l => (long)l.InputTokens);
        var totalOutput = logs.Sum(l => (long)l.OutputTokens);
        var avgLatency = totalCalls > 0 ? (int)Math.Round(logs.Average(l => l.LatencyMs)) : 0;

        var breakdown = logs
            .GroupBy(l => l.FeatureType.ToString())
            .Select(g => new AiFeatureBreakdownModel(
                g.Key,
                g.Count(),
                g.Count(x => x.IsSuccess),
                g.Count(x => !x.IsSuccess),
                g.Count(x => x.IsFallback),
                (int)Math.Round(g.Average(x => x.LatencyMs)),
                g.Sum(x => (long)x.InputTokens),
                g.Sum(x => (long)x.OutputTokens)))
            .OrderByDescending(b => b.TotalCalls)
            .ToList();

        var recent = logs
            .Take(30)
            .Select(l => new AiUsageLogItemModel(
                l.Id,
                l.FeatureType.ToString(),
                l.PromptTemplateName,
                l.PromptTemplateVersion,
                l.ModelName,
                l.InputTokens,
                l.OutputTokens,
                l.LatencyMs,
                l.IsSuccess,
                l.IsFallback,
                l.ErrorCode,
                l.CreatedAt))
            .ToList();

        return BusinessResult<AiUsageStatsModel>.Success(new AiUsageStatsModel(
            totalCalls,
            successCount,
            failureCount,
            fallbackCount,
            successRate,
            totalInput,
            totalOutput,
            avgLatency,
            breakdown,
            recent));
    }

    public async Task<BusinessResult<AdminSecuritySummaryModel>> GetSecuritySummaryAsync(CancellationToken cancellationToken = default)
    {
        var users = await _userManager.Users.AsNoTracking().ToListAsync(cancellationToken);
        var teachersCount = 0;
        var studentsCount = 0;
        var adminsCount = 0;

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var r = roles.FirstOrDefault();
            if (r == AppRoles.Teacher) teachersCount++;
            else if (r == AppRoles.Admin) adminsCount++;
            else studentsCount++;
        }

        var counts = await _adminRepository.GetSystemCountsAsync(cancellationToken);

        IReadOnlyList<RateLimitPolicyInfoModel> policies =
        [
            new("AuthPolicy", "Giriş / Kayıt (IP Bazlı)", "10 istek / dakika"),
            new("GeneralApiPolicy", "Genel API (Kullanıcı / IP Bazlı)", "120 istek / dakika"),
            new("AiTeacherStudioPolicy", "Öğretmen AI Üretimi (Kullanıcı Bazlı)", "20 istek / saat"),
            new("AiSocraticStudentPolicy", "Sokratik Asistan (Öğrenci Bazlı)", "30 mesaj / saat, oturum başı 20 mesaj")
        ];

        return BusinessResult<AdminSecuritySummaryModel>.Success(new AdminSecuritySummaryModel(
            users.Count,
            users.Count(u => u.IsActive),
            teachersCount,
            studentsCount,
            adminsCount,
            counts.TotalClassrooms,
            counts.ActiveClassrooms,
            counts.TotalLessonPlans,
            counts.TotalQuizzes,
            counts.TotalQuizSubmissions,
            counts.TotalExitTickets,
            counts.TotalSocraticSessions,
            counts.TotalAiRequests,
            PiiSanitizerActive: true,
            SecurityHeadersActive: true,
            LockoutEnabled: true,
            PasswordMinLength: 8,
            policies));
    }
}
