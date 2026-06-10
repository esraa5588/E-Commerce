using E_Commerce.BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IImageManager _imageManager;

        public ImagesController(IImageManager imageManager)
        {
            _imageManager = imageManager;
        }

        [HttpPost("products")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult> UploadProductImage([FromForm] ImageUploadDto dto)
        {
            var result = await _imageManager.UploadAsync(dto, "products");

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("categories")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult> UploadCategoryImage([FromForm] ImageUploadDto dto)
        {
            var result = await _imageManager
                .UploadAsync(dto, "categories");

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

    }
}