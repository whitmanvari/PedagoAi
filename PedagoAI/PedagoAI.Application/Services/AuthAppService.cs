using AutoMapper;
using FluentValidation;
using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.Auth;
using PedagoAI.Business.Services.Auth;

namespace PedagoAI.Application.Services;

public interface IAuthAppService
{
    Task<ApplicationResult<AuthResponseDto>> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<AuthResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<UserProfileDto>> GetMeAsync(Guid userId, CancellationToken cancellationToken = default);
}

public class AuthAppService : IAuthAppService
{
    private readonly IAuthBusinessService _authBusinessService;
    private readonly IValidator<RegisterRequestDto> _registerValidator;
    private readonly IValidator<LoginRequestDto> _loginValidator;
    private readonly IMapper _mapper;

    public AuthAppService(
        IAuthBusinessService authBusinessService,
        IValidator<RegisterRequestDto> registerValidator,
        IValidator<LoginRequestDto> loginValidator,
        IMapper mapper)
    {
        _authBusinessService = authBusinessService;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
        _mapper = mapper;
    }

    public async Task<ApplicationResult<AuthResponseDto>> RegisterAsync(
        RegisterRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _registerValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return new ApplicationResult<AuthResponseDto>(
                400,
                ApiResponse<AuthResponseDto>.Fail(
                    "VALIDATION_ERROR",
                    "Girilen bilgilerde doğrulama hataları bulunmaktadır.",
                    validation.ToDictionary()));
        }

        var result = await _authBusinessService.RegisterAsync(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password,
            request.Role,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<AuthResponseDto>(
                result.StatusCode,
                ApiResponse<AuthResponseDto>.Fail(
                    result.ErrorCode ?? "REGISTRATION_FAILED",
                    result.Message ?? "Kayıt işlemi başarısız.",
                    result.ValidationErrors));
        }

        var userDto = _mapper.Map<UserProfileDto>(result.Data.User);
        userDto.Role = result.Data.Role;

        var response = new AuthResponseDto
        {
            AccessToken = result.Data.AccessToken,
            ExpiresAt = result.Data.ExpiresAt,
            User = userDto
        };

        return new ApplicationResult<AuthResponseDto>(
            result.StatusCode,
            ApiResponse<AuthResponseDto>.Ok(response, result.Message));
    }

    public async Task<ApplicationResult<AuthResponseDto>> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _loginValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return new ApplicationResult<AuthResponseDto>(
                400,
                ApiResponse<AuthResponseDto>.Fail(
                    "VALIDATION_ERROR",
                    "Girilen bilgilerde doğrulama hataları bulunmaktadır.",
                    validation.ToDictionary()));
        }

        var result = await _authBusinessService.LoginAsync(request.Email, request.Password, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<AuthResponseDto>(
                result.StatusCode,
                ApiResponse<AuthResponseDto>.Fail(
                    result.ErrorCode ?? "UNAUTHORIZED",
                    result.Message ?? "Giriş başarısız."));
        }

        var userDto = _mapper.Map<UserProfileDto>(result.Data.User);
        userDto.Role = result.Data.Role;

        var response = new AuthResponseDto
        {
            AccessToken = result.Data.AccessToken,
            ExpiresAt = result.Data.ExpiresAt,
            User = userDto
        };

        return new ApplicationResult<AuthResponseDto>(
            result.StatusCode,
            ApiResponse<AuthResponseDto>.Ok(response, result.Message));
    }

    public async Task<ApplicationResult<UserProfileDto>> GetMeAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var result = await _authBusinessService.GetCurrentUserAsync(userId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<UserProfileDto>(
                result.StatusCode,
                ApiResponse<UserProfileDto>.Fail(
                    result.ErrorCode ?? "RESOURCE_NOT_FOUND",
                    result.Message ?? "Kullanıcı bilgisi alınamadı."));
        }

        var userDto = _mapper.Map<UserProfileDto>(result.Data.User);
        userDto.Role = result.Data.Role;

        return new ApplicationResult<UserProfileDto>(200, ApiResponse<UserProfileDto>.Ok(userDto));
    }
}
