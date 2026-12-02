using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PedagoAI.Application.Mappings;
using PedagoAI.Application.Services;
using PedagoAI.Application.Validators.Auth;

namespace PedagoAI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(AuthMappingProfile).Assembly);
        services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();
        services.AddScoped<IAuthAppService, AuthAppService>();
        services.AddScoped<IClassroomAppService, ClassroomAppService>();
        services.AddScoped<ITeachingStudioAppService, TeachingStudioAppService>();
        services.AddScoped<IAssessmentAppService, AssessmentAppService>();
        services.AddScoped<IAnalyticsAppService, AnalyticsAppService>();
        services.AddScoped<ISocraticAppService, SocraticAppService>();
        services.AddScoped<IAdminAppService, AdminAppService>();
        services.AddScoped<IGamificationAppService, GamificationAppService>();

        return services;
    }
}
