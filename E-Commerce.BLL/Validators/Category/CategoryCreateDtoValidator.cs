using FluentValidation;

namespace E_Commerce.BLL
{
    public class CategoryCreateDtoValidator : AbstractValidator<CategoryCreateDto>
    {
        public CategoryCreateDtoValidator()
        {
            RuleFor(c => c.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Category name is required.")
                .WithErrorCode("CAT-01")
                .MinimumLength(3)
                .WithMessage("Category name must be at least 3 characters.")
                .WithErrorCode("CAT-02")
                .MaximumLength(100)
                .WithMessage("Category name cannot exceed 100 characters.")
                .WithErrorCode("CAT-03");
        }
    }
}