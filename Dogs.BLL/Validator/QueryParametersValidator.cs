using Dogs.DAL.Enums;
using Dogs.DAL.Parameters;

namespace Dogs.BLL.Validator;

using FluentValidation;

public class QueryParametersValidator : AbstractValidator<QueryParameters>
{
    public QueryParametersValidator()
    {
        RuleFor(x => x.Attribute)
            .Must(x => string.IsNullOrEmpty(x) 
                       || new[] { "Id", "Name", "TailLenght", "Weight" }
                           .Contains(x, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Attribute must be one of: Id, Name, TailLenght, Weight");

        RuleFor(x => x.Order)
            .Must(x => x == null || Enum.IsDefined(typeof(Order), x))
            .WithMessage("Order must be 'Asc' or 'Desc'");

        RuleFor(x => x.PageNumber)
            .GreaterThan(0).When(x => x.PageNumber.HasValue)
            .WithMessage("PageNumber must be > 0");

        RuleFor(x => x.PageSize)
            .GreaterThan(0).When(x => x.PageSize.HasValue)
            .WithMessage("PageSize must be > 0");

        RuleFor(x => x)
            .Must(x => !(x.PageNumber.HasValue && !x.PageSize.HasValue))
            .WithMessage("PageSize is required when PageNumber is provided.");

        RuleFor(x => x)
            .Must(x => !(x.PageSize.HasValue && !x.PageNumber.HasValue))
            .WithMessage("PageNumber is required when PageSize is provided.");
    }
}
