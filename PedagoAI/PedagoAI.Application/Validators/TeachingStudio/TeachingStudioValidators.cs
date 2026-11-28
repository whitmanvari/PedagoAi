using FluentValidation;
using PedagoAI.Application.DTOs.TeachingStudio;
using PedagoAI.Entities.Enums;

namespace PedagoAI.Application.Validators.TeachingStudio;

public class GenerateLessonPlanRequestValidator : AbstractValidator<GenerateLessonPlanRequestDto>
{
    public GenerateLessonPlanRequestValidator()
    {
        RuleFor(x => x.Subject).NotEmpty().WithMessage("Ders adı zorunludur.").MaximumLength(100);
        RuleFor(x => x.GradeLevel).NotEmpty().WithMessage("Sınıf düzeyi zorunludur.").MaximumLength(50);
        RuleFor(x => x.Topic).NotEmpty().WithMessage("Konu zorunludur.").MaximumLength(200);
        RuleFor(x => x.DurationMinutes).InclusiveBetween(10, 240).WithMessage("Ders süresi 10 ile 240 dakika arasında olmalıdır.");
        RuleFor(x => x.InstructionalModel)
            .Must(v => Enum.TryParse<InstructionalModel>(v, true, out _))
            .WithMessage("Geçerli bir öğretim modeli seçiniz.");
    }
}

public class CreateLessonPlanRequestValidator : AbstractValidator<CreateLessonPlanRequestDto>
{
    public CreateLessonPlanRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık zorunludur.").MaximumLength(200);
        RuleFor(x => x.Subject).NotEmpty().WithMessage("Ders adı zorunludur.").MaximumLength(100);
        RuleFor(x => x.GradeLevel).NotEmpty().WithMessage("Sınıf düzeyi zorunludur.").MaximumLength(50);
        RuleFor(x => x.Topic).NotEmpty().WithMessage("Konu zorunludur.").MaximumLength(200);
        RuleFor(x => x.DurationMinutes).InclusiveBetween(10, 240);
        RuleFor(x => x.InstructionalModel).Must(v => Enum.TryParse<InstructionalModel>(v, true, out _));
    }
}

public class UpdateLessonPlanRequestValidator : AbstractValidator<UpdateLessonPlanRequestDto>
{
    public UpdateLessonPlanRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık zorunludur.").MaximumLength(200);
        RuleFor(x => x.DurationMinutes).InclusiveBetween(10, 240).WithMessage("Süre 10 ile 240 dakika arasında olmalıdır.");
        RuleFor(x => x.Content).NotNull();
    }
}

public class RecommendTeachingMethodsRequestValidator : AbstractValidator<RecommendTeachingMethodsRequestDto>
{
    public RecommendTeachingMethodsRequestValidator()
    {
        RuleFor(x => x.Subject).NotEmpty().WithMessage("Ders adı zorunludur.").MaximumLength(100);
        RuleFor(x => x.GradeLevel).NotEmpty().WithMessage("Sınıf düzeyi zorunludur.").MaximumLength(50);
        RuleFor(x => x.Topic).NotEmpty().WithMessage("Konu zorunludur.").MaximumLength(200);
    }
}

public class GenerateActivityRequestValidator : AbstractValidator<GenerateActivityRequestDto>
{
    public GenerateActivityRequestValidator()
    {
        RuleFor(x => x.Subject).NotEmpty().WithMessage("Ders adı zorunludur.").MaximumLength(100);
        RuleFor(x => x.GradeLevel).NotEmpty().WithMessage("Sınıf düzeyi zorunludur.").MaximumLength(50);
        RuleFor(x => x.Topic).NotEmpty().WithMessage("Konu zorunludur.").MaximumLength(200);
        RuleFor(x => x.ActivityType).NotEmpty().WithMessage("Etkinlik türü zorunludur.").MaximumLength(100);
        RuleFor(x => x.DurationMinutes).InclusiveBetween(5, 180).WithMessage("Süre 5 ile 180 dakika arasında olmalıdır.");
    }
}

public class CreateActivityRequestValidator : AbstractValidator<CreateActivityRequestDto>
{
    public CreateActivityRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık zorunludur.").MaximumLength(200);
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(100);
        RuleFor(x => x.GradeLevel).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Topic).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ActivityType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.DurationMinutes).InclusiveBetween(5, 180);
    }
}

public class UpdateActivityRequestValidator : AbstractValidator<UpdateActivityRequestDto>
{
    public UpdateActivityRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık zorunludur.").MaximumLength(200);
        RuleFor(x => x.ActivityType).NotEmpty().WithMessage("Etkinlik türü zorunludur.").MaximumLength(100);
        RuleFor(x => x.DurationMinutes).InclusiveBetween(5, 180);
        RuleFor(x => x.Content).NotNull();
    }
}

public class GenerateMaterialRequestValidator : AbstractValidator<GenerateMaterialRequestDto>
{
    public GenerateMaterialRequestValidator()
    {
        RuleFor(x => x.Subject).NotEmpty().WithMessage("Ders adı zorunludur.").MaximumLength(100);
        RuleFor(x => x.GradeLevel).NotEmpty().WithMessage("Sınıf düzeyi zorunludur.").MaximumLength(50);
        RuleFor(x => x.Topic).NotEmpty().WithMessage("Konu zorunludur.").MaximumLength(200);
        RuleFor(x => x.MaterialType)
            .Must(v => Enum.TryParse<LearningMaterialType>(v, true, out _))
            .WithMessage("Geçerli bir materyal türü seçiniz.");
    }
}

public class CreateMaterialRequestValidator : AbstractValidator<CreateMaterialRequestDto>
{
    public CreateMaterialRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık zorunludur.").MaximumLength(200);
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(100);
        RuleFor(x => x.GradeLevel).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Topic).NotEmpty().MaximumLength(200);
        RuleFor(x => x.MaterialType).Must(v => Enum.TryParse<LearningMaterialType>(v, true, out _));
    }
}

public class UpdateMaterialRequestValidator : AbstractValidator<UpdateMaterialRequestDto>
{
    public UpdateMaterialRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık zorunludur.").MaximumLength(200);
        RuleFor(x => x.MaterialType)
            .Must(v => Enum.TryParse<LearningMaterialType>(v, true, out _))
            .WithMessage("Geçerli bir materyal türü seçiniz.");
        RuleFor(x => x.Content).NotNull();
    }
}

public class PublishContentRequestValidator : AbstractValidator<PublishContentRequestDto>
{
    public PublishContentRequestValidator()
    {
        RuleFor(x => x.ClassroomId).NotEmpty().WithMessage("Yayınlanacak sınıf seçilmelidir.");
    }
}
