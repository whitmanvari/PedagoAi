using FluentValidation;
using PedagoAI.Application.DTOs.Classrooms;

namespace PedagoAI.Application.Validators.Classrooms;

public class CreateClassroomRequestValidator : AbstractValidator<CreateClassroomRequestDto>
{
    public CreateClassroomRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Sınıf adı zorunludur.")
            .MaximumLength(150).WithMessage("Sınıf adı en fazla 150 karakter olabilir.");

        RuleFor(x => x.Subject)
            .NotEmpty().WithMessage("Ders alanı zorunludur.")
            .MaximumLength(100).WithMessage("Ders adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.GradeLevel)
            .NotEmpty().WithMessage("Sınıf düzeyi zorunludur.")
            .MaximumLength(50).WithMessage("Sınıf düzeyi en fazla 50 karakter olabilir.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Açıklama en fazla 1000 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.Description));
    }
}

public class UpdateClassroomRequestValidator : AbstractValidator<UpdateClassroomRequestDto>
{
    public UpdateClassroomRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Sınıf adı zorunludur.")
            .MaximumLength(150).WithMessage("Sınıf adı en fazla 150 karakter olabilir.");

        RuleFor(x => x.Subject)
            .NotEmpty().WithMessage("Ders alanı zorunludur.")
            .MaximumLength(100).WithMessage("Ders adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.GradeLevel)
            .NotEmpty().WithMessage("Sınıf düzeyi zorunludur.")
            .MaximumLength(50).WithMessage("Sınıf düzeyi en fazla 50 karakter olabilir.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Açıklama en fazla 1000 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.Description));
    }
}

public class JoinClassroomRequestValidator : AbstractValidator<JoinClassroomRequestDto>
{
    public JoinClassroomRequestValidator()
    {
        RuleFor(x => x.JoinCode)
            .NotEmpty().WithMessage("Katılım kodu zorunludur.")
            .MinimumLength(6).WithMessage("Katılım kodu en az 6 karakter olmalıdır.")
            .MaximumLength(16).WithMessage("Katılım kodu en fazla 16 karakter olabilir.")
            .Matches("^[a-zA-Z0-9]+$").WithMessage("Katılım kodu yalnızca harf ve rakam içerebilir.");
    }
}
