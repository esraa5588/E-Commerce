using FluentValidation;

namespace E_Commerce.BLL
{
    public class LoginRequestValidator : AbstractValidator<LoginRequestDto>
    {
        public LoginRequestValidator()
        {
            RuleFor(u => u.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Email is required.")
                .WithErrorCode("AUTH-01")
                .EmailAddress()
                .WithMessage("Invalid email format.")
                .WithErrorCode("AUTH-02");

            RuleFor(u => u.Password)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Password is required.")
                .WithErrorCode("AUTH-03")
                .MinimumLength(8)
                .WithMessage("Password must be at least 8 characters.")
                .WithErrorCode("AUTH-04");
        }
    }
}