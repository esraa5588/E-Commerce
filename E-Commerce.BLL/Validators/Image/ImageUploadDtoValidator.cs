using FluentValidation;

namespace E_Commerce.BLL
{
    public class ImageUploadDtoValidator: AbstractValidator<ImageUploadDto>
    {
        public ImageUploadDtoValidator()
        {
            RuleFor(x => x.File)
                .NotNull()
                .WithMessage("Image file is required.")
                .WithErrorCode("IMG-01");

            When(x => x.File != null, () =>
            {
                RuleFor(x => x.File.Length)
                    .GreaterThan(0)
                    .WithMessage("Image file is empty.")
                    .WithErrorCode("IMG-02");

                RuleFor(x => x.File.Length)
                    .LessThanOrEqualTo(5 * 1024 * 1024)
                    .WithMessage("Image size must not exceed 5 MB.")
                    .WithErrorCode("IMG-03");

                RuleFor(x => x.File)
                    .Must(file =>
                    {
                        var extension =
                            Path.GetExtension(file.FileName)
                                .ToLower();

                        return extension is
                            ".jpg" or
                            ".jpeg" or
                            ".png" or
                            ".webp";
                    })
                    .WithMessage("Only jpg, jpeg, png and webp files are allowed.")
                    .WithErrorCode("IMG-04");
            });
        }
    }
}