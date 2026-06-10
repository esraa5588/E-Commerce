using FluentValidation;

namespace E_Commerce.BLL
{
    public class ProductCreateDtoValidator : AbstractValidator<ProductCreateDto>
    {
        public ProductCreateDtoValidator()
        {
            RuleFor(p => p.Title)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Title is required.")
                .WithErrorCode("ERR-01")
                .MinimumLength(3)
                .WithMessage("Title must be at least 3 characters long.")
                .WithErrorCode("ERR-02")
                .MaximumLength(100)
                .WithMessage("Title cannot exceed 100 characters.")
                .WithErrorCode("ERR-03");

            RuleFor(p => p.Description)
                .MaximumLength(500)
                .WithMessage("Description cannot exceed 500 characters.")
                .WithErrorCode("ERR-04");

            RuleFor(p => p.Price)
                .GreaterThan(0)
                .WithMessage("Price must be greater than 0.")
                .WithErrorCode("ERR-05");

            RuleFor(p => p.Count)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Count cannot be negative.")
                .WithErrorCode("ERR-06");

            RuleFor(p => p.CategoryId)
                .GreaterThan(0)
                .WithMessage("Category Id must be greater than 0.")
                .WithErrorCode("ERR-07");
        }
    }
}