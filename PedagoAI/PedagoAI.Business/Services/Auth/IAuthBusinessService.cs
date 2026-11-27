using PedagoAI.Business.Common;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Business.Services.Auth;

public record AuthOutcome(ApplicationUser User, string Role, string AccessToken, DateTime ExpiresAt);
public record UserProfileOutcome(ApplicationUser User, string Role);

public interface IAuthBusinessService
{
    Task<BusinessResult<AuthOutcome>> RegisterAsync(
        string firstName,
        string lastName,
        string email,
        string password,
        string role,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<AuthOutcome>> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<UserProfileOutcome>> GetCurrentUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
