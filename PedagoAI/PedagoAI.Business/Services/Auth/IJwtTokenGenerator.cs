using PedagoAI.Entities.Identity;

namespace PedagoAI.Business.Services.Auth;

public record GeneratedTokenResult(string AccessToken, DateTime ExpiresAt);

public interface IJwtTokenGenerator
{
    GeneratedTokenResult GenerateToken(ApplicationUser user, string role);
}
