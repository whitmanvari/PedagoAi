using Microsoft.AspNetCore.Identity;
using PedagoAI.Business.Common;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Business.Services.Auth;

public class AuthBusinessService : IAuthBusinessService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthBusinessService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<BusinessResult<AuthOutcome>> RegisterAsync(
        string firstName,
        string lastName,
        string email,
        string password,
        string role,
        CancellationToken cancellationToken = default)
    {
        var normalizedRole = AppRoles.SelfRegistrable
            .FirstOrDefault(r => string.Equals(r, role?.Trim(), StringComparison.OrdinalIgnoreCase));

        if (normalizedRole is null)
        {
            return BusinessResult<AuthOutcome>.Failure(
                400,
                "INVALID_ROLE",
                "Halka açık kayıt yalnızca Teacher veya Student rolü ile yapılabilir.");
        }

        var normalizedEmail = email.Trim();
        var existingUser = await _userManager.FindByEmailAsync(normalizedEmail);
        if (existingUser is not null)
        {
            return BusinessResult<AuthOutcome>.Failure(
                409,
                "EMAIL_ALREADY_EXISTS",
                "Bu e-posta adresi ile kayıtlı bir kullanıcı zaten mevcut.");
        }

        if (!await _roleManager.RoleExistsAsync(normalizedRole))
        {
            await _roleManager.CreateAsync(new IdentityRole<Guid>(normalizedRole));
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            Email = normalizedEmail,
            UserName = normalizedEmail,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await _userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors
                .GroupBy(e => e.Code)
                .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray());

            return BusinessResult<AuthOutcome>.Failure(
                400,
                "REGISTRATION_FAILED",
                "Kullanıcı kaydı oluşturulamadı.",
                errors);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, normalizedRole);
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return BusinessResult<AuthOutcome>.Failure(
                500,
                "ROLE_ASSIGNMENT_FAILED",
                "Kullanıcı rolü atanırken bir hata oluştu.");
        }

        var token = _jwtTokenGenerator.GenerateToken(user, normalizedRole);
        return BusinessResult<AuthOutcome>.Success(
            new AuthOutcome(user, normalizedRole, token.AccessToken, token.ExpiresAt),
            201,
            "Kayıt başarıyla tamamlandı.");
    }

    public async Task<BusinessResult<AuthOutcome>> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email.Trim());
        if (user is null)
        {
            return BusinessResult<AuthOutcome>.Failure(
                401,
                "INVALID_CREDENTIALS",
                "E-posta adresi veya parola hatalı.");
        }

        if (!user.IsActive)
        {
            return BusinessResult<AuthOutcome>.Failure(
                403,
                "ACCOUNT_INACTIVE",
                "Hesabınız pasif durumdadır. Sistem yöneticisi ile iletişime geçin.");
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return BusinessResult<AuthOutcome>.Failure(
                423,
                "ACCOUNT_LOCKED",
                "Çok fazla hatalı giriş denemesi nedeniyle hesabınız geçici olarak kilitlenmiştir.");
        }

        var isValidPassword = await _userManager.CheckPasswordAsync(user, password);
        if (!isValidPassword)
        {
            await _userManager.AccessFailedAsync(user);
            return BusinessResult<AuthOutcome>.Failure(
                401,
                "INVALID_CREDENTIALS",
                "E-posta adresi veya parola hatalı.");
        }

        await _userManager.ResetAccessFailedCountAsync(user);

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? AppRoles.Student;
        var token = _jwtTokenGenerator.GenerateToken(user, role);

        return BusinessResult<AuthOutcome>.Success(
            new AuthOutcome(user, role, token.AccessToken, token.ExpiresAt),
            200,
            "Giriş başarılı.");
    }

    public async Task<BusinessResult<UserProfileOutcome>> GetCurrentUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return BusinessResult<UserProfileOutcome>.Failure(
                404,
                "RESOURCE_NOT_FOUND",
                "Kullanıcı bulunamadı.");
        }

        if (!user.IsActive)
        {
            return BusinessResult<UserProfileOutcome>.Failure(
                403,
                "ACCOUNT_INACTIVE",
                "Hesabınız pasif durumdadır.");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? AppRoles.Student;

        return BusinessResult<UserProfileOutcome>.Success(new UserProfileOutcome(user, role));
    }
}
