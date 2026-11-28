using FluentValidation;
using PedagoAI.Application.DTOs.Assessment;
using PedagoAI.Entities.Enums;

namespace PedagoAI.Application.Validators.Assessment;

public class GenerateQuizRequestValidator : AbstractValidator<GenerateQuizRequestDto>
{
    public GenerateQuizRequestValidator()
    {
        RuleFor(x => x.Subject).NotEmpty().WithMessage("Ders adı zorunludur.").MaximumLength(100);
        RuleFor(x => x.GradeLevel).NotEmpty().WithMessage("Sınıf düzeyi zorunludur.").MaximumLength(50);
        RuleFor(x => x.Topic).NotEmpty().WithMessage("Konu zorunludur.").MaximumLength(200);
        RuleFor(x => x.QuestionCount).InclusiveBetween(1, 20).WithMessage("Soru sayısı 1 ile 20 arasında olmalıdır.");
        RuleFor(x => x.Difficulty)
            .Must(v => Enum.TryParse<DifficultyLevel>(v, true, out _))
            .WithMessage("Geçerli bir zorluk düzeyi seçiniz.");
        RuleFor(x => x.QuestionTypes)
            .NotEmpty().WithMessage("En az bir soru tipi seçilmelidir.")
            .Must(list => list.All(t => Enum.TryParse<QuestionType>(t, true, out _)))
            .WithMessage("Geçersiz soru tipi seçildi.");
        RuleFor(x => x.BloomLevels)
            .NotEmpty().WithMessage("En az bir Bloom taksonomisi düzeyi seçilmelidir.")
            .Must(list => list.All(b => Enum.TryParse<BloomLevel>(b, true, out _)))
            .WithMessage("Geçersiz Bloom düzeyi seçildi.");
    }
}

public class QuestionDraftValidator : AbstractValidator<QuestionDraftDto>
{
    public QuestionDraftValidator()
    {
        RuleFor(x => x.QuestionText).NotEmpty().WithMessage("Soru metni zorunludur.").MaximumLength(1500);
        RuleFor(x => x.QuestionType).Must(v => Enum.TryParse<QuestionType>(v, true, out _)).WithMessage("Geçersiz soru tipi.");
        RuleFor(x => x.Difficulty).Must(v => Enum.TryParse<DifficultyLevel>(v, true, out _)).WithMessage("Geçersiz zorluk düzeyi.");
        RuleFor(x => x.BloomLevel).Must(v => Enum.TryParse<BloomLevel>(v, true, out _)).WithMessage("Geçersiz Bloom düzeyi.");
        RuleFor(x => x.CorrectAnswer).NotEmpty().WithMessage("Doğru cevap / beklenen yanıt zorunludur.").MaximumLength(1000);
        RuleFor(x => x.Points).GreaterThan(0).LessThanOrEqualTo(100);
    }
}

public class CreateQuizRequestValidator : AbstractValidator<CreateQuizRequestDto>
{
    public CreateQuizRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Quiz başlığı zorunludur.").MaximumLength(200);
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(100);
        RuleFor(x => x.GradeLevel).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Topic).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Questions).NotEmpty().WithMessage("En az bir soru eklenmelidir.");
        RuleForEach(x => x.Questions).SetValidator(new QuestionDraftValidator());
    }
}

public class UpdateQuizRequestValidator : AbstractValidator<UpdateQuizRequestDto>
{
    public UpdateQuizRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Quiz başlığı zorunludur.").MaximumLength(200);
        RuleFor(x => x.Questions).NotEmpty().WithMessage("En az bir soru bulunmalıdır.");
        RuleForEach(x => x.Questions).SetValidator(new QuestionDraftValidator());
    }
}

public class SubmitQuizRequestValidator : AbstractValidator<SubmitQuizRequestDto>
{
    public SubmitQuizRequestValidator()
    {
        RuleFor(x => x.Answers).NotNull();
    }
}

public class ReviewSubmissionRequestValidator : AbstractValidator<ReviewSubmissionRequestDto>
{
    public ReviewSubmissionRequestValidator()
    {
        RuleFor(x => x.AnswerReviews).NotNull();
        RuleFor(x => x.OverallTeacherFeedback).MaximumLength(2000).When(x => !string.IsNullOrEmpty(x.OverallTeacherFeedback));
    }
}

public class MisconceptionAnalysisRequestValidator : AbstractValidator<MisconceptionAnalysisRequestDto>
{
    public MisconceptionAnalysisRequestValidator()
    {
        RuleFor(x => x.SubmissionId).NotEmpty().WithMessage("Gönderim kimliği zorunludur.");
    }
}
