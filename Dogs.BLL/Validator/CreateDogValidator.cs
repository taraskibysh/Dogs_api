using Dogs.BLL.Dtos;
using FluentValidation;

namespace Dogs.BLL.Validator;

public class CreateDogDtoValidator : AbstractValidator<CreateDogDto>
{
    public CreateDogDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(50);

        RuleFor(x => x.Colors)
            .NotEmpty().WithMessage("Color is required")
            .MaximumLength(100);

        RuleFor(x => x.TailLenght)
            .GreaterThanOrEqualTo(0).WithMessage("TailLength must be >= 0");

        RuleFor(x => x.Weight)
            .GreaterThan(0).WithMessage("Weight must be > 0");
    }
}