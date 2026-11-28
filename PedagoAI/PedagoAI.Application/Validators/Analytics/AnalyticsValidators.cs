using FluentValidation;
using PedagoAI.Application.DTOs.Analytics;
using PedagoAI.Entities.Enums;

namespace PedagoAI.Application.Validators.Analytics;

public class CreateExitTicketRequestValidator : AbstractValidator<CreateExitTicketRequestDto>
{
    public CreateExitTicketRequestValidator()
    {
        RuleFor(x => x.ClassroomId)
            .NotEmpty().WithMessage("Sınıf seçimi zorunludur.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Exit Ticket başlığı zorunludur.")
            .MaximumLength(200).WithMessage("Başlık en fazla 200 karakter olabilir.");

        RuleFor(x => x.Prompts)
            .NotEmpty().WithMessage("En az 1 soru girmelisiniz.")
            .Must(list => list.Count <= 3).WithMessage("En fazla 3 Exit Ticket sorusu ekleyebilirsiniz.");

        RuleForEach(x => x.Prompts)
            .NotEmpty().WithMessage("Soru metni boş olamaz.")
            .MaximumLength(500).WithMessage("Her soru en fazla 500 karakter olabilir.");
    }
}

public class SubmitExitTicketRequestValidator : AbstractValidator<SubmitExitTicketRequestDto>
{
    public SubmitExitTicketRequestValidator()
    {
        RuleFor(x => x.ConfidenceRating)
            .InclusiveBetween(1, 5).WithMessage("Güven düzeyi 1 ile 5 arasında olmalıdır.");

        RuleFor(x => x.Responses)
            .NotEmpty().WithMessage("En az bir soruyu yanıtlamalısınız.");

        RuleForEach(x => x.Responses).ChildRules(item =>
        {
            item.RuleFor(r => r.PromptIndex)
                .GreaterThanOrEqualTo(0);

            item.RuleFor(r => r.AnswerText)
                .NotEmpty().WithMessage("Yanıt metni boş olamaz.")
                .MaximumLength(1500).WithMessage("Yanıt en fazla 1500 karakter olabilir.");
        });
    }
}

public class UpdateRecommendationStatusRequestValidator : AbstractValidator<UpdateRecommendationStatusRequestDto>
{
    public UpdateRecommendationStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Durum alanı zorunludur.")
            .Must(v => Enum.TryParse<RecommendationStatus>(v, true, out _))
            .WithMessage("Geçersiz öneri durumu. (New, Acknowledged veya Applied)");
    }
}
