using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PedagoAI.Business.AI;
using PedagoAI.Business.Options;
using PedagoAI.Business.Privacy;
using PedagoAI.Business.Services.Admin;
using PedagoAI.Business.Services.Analytics;
using PedagoAI.Business.Services.Assessment;
using PedagoAI.Business.Services.Auth;
using PedagoAI.Business.Services.Classrooms;
using PedagoAI.Business.Services.Gamification;
using PedagoAI.Business.Services.Socratic;
using PedagoAI.Business.Services.TeachingStudio;
using PedagoAI.DataAccess.Repositories;
using PedagoAI.DataAccess.UnitOfWork;

namespace PedagoAI.Business;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(options =>
        {
            var section = configuration.GetSection(JwtOptions.SectionName);
            options.Key = section[nameof(JwtOptions.Key)] ?? string.Empty;
            options.Issuer = section[nameof(JwtOptions.Issuer)] ?? options.Issuer;
            options.Audience = section[nameof(JwtOptions.Audience)] ?? options.Audience;
            if (int.TryParse(section[nameof(JwtOptions.ExpiryMinutes)], out var expiryMinutes))
            {
                options.ExpiryMinutes = expiryMinutes;
            }
        });

        services.Configure<AiOptions>(options =>
        {
            var section = configuration.GetSection(AiOptions.SectionName);
            options.Provider = section[nameof(AiOptions.Provider)] ?? options.Provider;
            options.BaseUrl = section[nameof(AiOptions.BaseUrl)] ?? options.BaseUrl;
            options.ApiKey = section[nameof(AiOptions.ApiKey)] ?? string.Empty;
            options.Model = section[nameof(AiOptions.Model)] ?? options.Model;

            var configuredFallbacks = section.GetSection(nameof(AiOptions.FallbackModels))
                .GetChildren()
                .Select(c => c.Value)
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .Select(v => v!.Trim())
                .ToList();

            if (configuredFallbacks.Count > 0)
            {
                options.FallbackModels = configuredFallbacks;
            }

            if (int.TryParse(section[nameof(AiOptions.TimeoutSeconds)], out var timeoutSeconds))
            {
                options.TimeoutSeconds = timeoutSeconds;
            }

            if (int.TryParse(section[nameof(AiOptions.PerAttemptTimeoutSeconds)], out var perAttemptTimeoutSeconds))
            {
                options.PerAttemptTimeoutSeconds = perAttemptTimeoutSeconds;
            }

            if (int.TryParse(section[nameof(AiOptions.MaxOutputTokens)], out var maxOutputTokens))
            {
                options.MaxOutputTokens = maxOutputTokens;
            }
        });

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IClassroomRepository, ClassroomRepository>();
        services.AddScoped<ITeachingStudioRepository, TeachingStudioRepository>();
        services.AddScoped<IAssessmentRepository, AssessmentRepository>();
        services.AddScoped<IAnalyticsRepository, AnalyticsRepository>();
        services.AddScoped<ISocraticRepository, SocraticRepository>();
        services.AddScoped<IAdminRepository, AdminRepository>();
        services.AddScoped<IGamificationRepository, GamificationRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddSingleton<IPiiSanitizerService, PiiSanitizerService>();
        services.AddSingleton<AIResponseValidator>();
        services.AddSingleton<DeterministicGradingEngine>();

        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IAuthBusinessService, AuthBusinessService>();
        services.AddScoped<IClassroomBusinessService, ClassroomBusinessService>();
        services.AddScoped<ITeachingStudioBusinessService, TeachingStudioBusinessService>();
        services.AddScoped<IAssessmentBusinessService, AssessmentBusinessService>();
        services.AddScoped<IAnalyticsBusinessService, AnalyticsBusinessService>();
        services.AddScoped<ISocraticBusinessService, SocraticBusinessService>();
        services.AddScoped<IAdminBusinessService, AdminBusinessService>();
        services.AddScoped<IGamificationService, GamificationService>();

        return services;
    }
}
