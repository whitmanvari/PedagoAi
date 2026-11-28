using FluentValidation;
using PedagoAI.Application.DTOs.Socratic;

namespace PedagoAI.Application.Validators.Socratic;

public class StartSocraticSessionRequestValidator : AbstractValidator<StartSocraticSessionRequestDto>
{
    public StartSocraticSessionRequestValidator()
    {
        RuleFor(x => x.ClassroomId)
            .NotEmpty().WithMessage("Sınıf seçimi zorunludur.");

        RuleFor(x => x.TopicContext)
            .NotEmpty().WithMessage("Konu başlığı zorunludur.")
            .MaximumLength(300).WithMessage("Konu başlığı en fazla 300 karakter olabilir.");

        RuleFor(x => x.InitialQuestion)
            .NotEmpty().WithMessage("Sorunuzu veya takıldığınız noktayı yazmalısınız.")
            .MaximumLength(2000).WithMessage("Mesaj en fazla 2000 karakter olabilir.");
    }
}

public class SendSocraticMessageRequestValidator : AbstractValidator<SendSocraticMessageRequestDto>
{
    public SendSocraticMessageRequestValidator()
    {
        RuleFor(x => x.MessageText)
            .NotEmpty().WithMessage("Mesaj boş olamaz.")
            .MaximumLength(2000).WithMessage("Mesaj en fazla 2000 karakter olabilir.");
    }
}
