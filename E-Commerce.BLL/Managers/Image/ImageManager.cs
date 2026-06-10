using FluentValidation;
using E_Commerce.Common;
using Microsoft.AspNetCore.Hosting;

namespace E_Commerce.BLL
{
    public class ImageManager : IImageManager
    {
        private readonly IWebHostEnvironment _environment;
        private readonly IValidator<ImageUploadDto> _validator;

        public ImageManager(
            IWebHostEnvironment environment,
            IValidator<ImageUploadDto> validator)
        {
            _environment = environment;
            _validator = validator;
        }

        public async Task<GeneralResult<ImageResponseDto>> UploadAsync(ImageUploadDto dto,string folderName)
        {
            var validationResult = await _validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.errors();
                return GeneralResult<ImageResponseDto>
                    .Fail(errors);
            }

            string uploadsFolder =
                Path.Combine(
                    _environment.WebRootPath,
                    "images",
                    folderName);

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string fileName =
                $"{Guid.NewGuid()}{Path.GetExtension(dto.File.FileName)}";

            string filePath =
                Path.Combine(
                    uploadsFolder,
                    fileName);

            using FileStream stream =
                new(filePath, FileMode.Create);

            await dto.File.CopyToAsync(stream);

            string fileUrl =
                $"/images/{folderName}/{fileName}";

            return GeneralResult<ImageResponseDto>
                .SuccessResult(
                    new ImageResponseDto
                    {
                        FileName = fileName,
                        FileUrl = fileUrl
                    },
                    "Image uploaded successfully");
        }
    }
}