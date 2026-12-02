using FluentValidation;
using PedagoAI.Application.DTOs.Gamification;

namespace PedagoAI.Application.Validators.Gamification;

public class CompleteOnboardingRequestValidator : AbstractValidator<CompleteOnboardingRequestDto>
{
    public CompleteOnboardingRequestValidator()
    {
        RuleFor(x => x.LearningGoal)
            .NotEmpty().WithMessage("Öğrenme hedefi seçimi zorunludur.")
            .MaximumLength(200).WithMessage("Öğrenme hedefi en fazla 200 karakter olabilir.");

        RuleFor(x => x.StudyStyle)
            .MaximumLength(100).WithMessage("Çalışma stili en fazla 100 karakter olabilir.")
            .When(x => !string.IsNullOrWhiteSpace(x.StudyStyle));

        RuleFor(x => x.SelectedMascotTheme)
            .MaximumLength(100).WithMessage("Maskot teması en fazla 100 karakter olabilir.")
            .When(x => !string.IsNullOrWhiteSpace(x.SelectedMascotTheme));
    }
}

public class AwardBonusXpRequestValidator : AbstractValidator<AwardBonusXpRequestDto>
{
    public AwardBonusXpRequestValidator()
    {
        RuleFor(x => x.StudentId)
            .NotEmpty().WithMessage("Öğrenci seçimi zorunludur.");

        RuleFor(x => x.XpAmount)
            .InclusiveBetween(5, 250)
            .WithMessage("Bonus XP miktarı 5 ile 250 arasında olmalıdır.");

        RuleFor(x => x.CoinAmount)
            .InclusiveBetween(0, 100)
            .WithMessage("Bonus PedagoPuan miktarı 0 ile 100 arasında olmalıdır.")
            .When(x => x.CoinAmount.HasValue);

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Bonus XP gerekçesi zorunludur.")
            .MinimumLength(3).WithMessage("Gerekçe en az 3 karakter olmalıdır.")
            .MaximumLength(300).WithMessage("Gerekçe en fazla 300 karakter olabilir.");
    }
}
