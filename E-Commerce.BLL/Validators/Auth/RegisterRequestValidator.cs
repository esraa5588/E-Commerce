using FluentValidation;

namespace E_Commerce.BLL
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequestDto>
    {
        public RegisterRequestValidator()
        {
            RuleFor(u => u.FirstName)
                .NotEmpty()
                .WithMessage("First name is required.")
                .WithErrorCode("AUTH-01");

            RuleFor(u => u.LastName)
                .NotEmpty()
                .WithMessage("Last name is required.")
                .WithErrorCode("AUTH-02");

            RuleFor(u => u.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Email is required.")
                .WithErrorCode("AUTH-03")
                .EmailAddress()
                .WithMessage("Invalid email format.")
                .WithErrorCode("AUTH-04");

            RuleFor(u => u.Password)
                 .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Password is required.")
                .WithErrorCode("AUTH-05")
                .MinimumLength(8)
                .WithMessage("Password must be at least 8 characters.")
                .WithErrorCode("AUTH-06")
                .Matches("[A-Z]")
                .WithMessage("Password must contain an uppercase letter.")
                .WithErrorCode("AUTH-07")
                .Matches("[0-9]")
                .WithMessage("Password must contain a digit.")
                .WithErrorCode("AUTH-08")
                .Matches("[^a-zA-Z0-9]")
                .WithMessage("Password must contain a special character.")
                .WithErrorCode("AUTH-09");

            RuleFor(u => u.ConfirmPassword)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Confirm Password is required.")
                .WithErrorCode("AUTH-10")
                .Equal(u => u.Password)
                .WithMessage("Passwords do not match.")
                .WithErrorCode("AUTH-11");
        }
    }
}