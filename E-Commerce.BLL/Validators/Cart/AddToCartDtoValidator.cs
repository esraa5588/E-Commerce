using FluentValidation;

namespace E_Commerce.BLL
{
    public class AddToCartDtoValidator : AbstractValidator<AddToCartDto>
    {
        public AddToCartDtoValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0)
                .WithMessage("Product Id must be greater than 0.")
                .WithErrorCode("CRT-01");

            RuleFor(x => x.Quantity)
               .GreaterThan(0)
               .WithMessage("Quantity must be greater than 0.")
               .WithErrorCode("CRT-02")
               .LessThanOrEqualTo(100)
               .WithMessage("Quantity cannot exceed 100.")
               .WithErrorCode("CRT-03");
        }
    }
}
