using E_Commerce.Common;
namespace E_Commerce.BLL
{
    public interface IImageManager
    {
        Task<GeneralResult<ImageResponseDto>> UploadAsync(ImageUploadDto dto, string folderName);
    }
}
