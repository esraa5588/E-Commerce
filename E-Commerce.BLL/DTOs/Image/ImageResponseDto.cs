namespace E_Commerce.BLL
{
    public sealed class ImageResponseDto
    {
        public string FileName { get; init; } = string.Empty;
        public string FileUrl { get; init; } = string.Empty;
    }

    // public record ImageResponseDto(string FileName,string FileUrl);
}
