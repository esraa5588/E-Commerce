using Microsoft.AspNetCore.Http;

namespace E_Commerce.BLL
{
    public sealed class ImageUploadDto
    {
        public required IFormFile File { get; init; }
    }

   // public sealed record ImageUploadDto(IFormFile File);
}
