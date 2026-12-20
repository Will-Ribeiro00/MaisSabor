using FluentValidation;
using MaisSabor.Communication.Requests;
using MaisSabor.Domain.Extensions;
using MaisSabor.Domain.ValueObjects;
using MaisSabor.Exception;

namespace MaisSabor.Application.UseCases.Products.Register;

public class RegisterProductValidator : AbstractValidator<RequestRegisterProduct>
{
    public RegisterProductValidator()
    {
       RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ResourceMessageException.PRODUCT_NAME_EMPTY)
            .MaximumLength(MaisSaborRuleConstants.PRODUCT_NAME_MAX_LENGTH).WithMessage(ResourceMessageException.PRODUCT_NAME_TOO_LONG);

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage(ResourceMessageException.PRODUCT_CATEGORY_INVALID);

        RuleFor(x => x.Price)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage(ResourceMessageException.PRODUCT_PRICE_REQUIRED)
            .GreaterThan(0).WithMessage(ResourceMessageException.PRODUCT_PRICE_INVALID)
            .When(x => x.Category.HasOwnPrice());
    }
}
