using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using E_Commerce.BLL;
using E_Commerce.Common;

namespace E_Commerce.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryManager _categoryManager;

        public CategoriesController(ICategoryManager categoryManager)
        {
            _categoryManager = categoryManager;
        }

        [HttpGet]
        public async Task<ActionResult<GeneralResult<IEnumerable<CategoryReadDto>>>> GetAllAsync()
        {
            var categories = await _categoryManager.GetAllCategoriesAsync();
            return Ok(categories);
        }


        [HttpGet("{id:int}")]
        public async Task<ActionResult<GeneralResult<CategoryReadDto>>> GetByIdAsync(int id)
        {
            var result = await _categoryManager.GetCategoryByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }


        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<GeneralResult<CategoryReadDto>>> Create(CategoryCreateDto categoryCreateDto)
        {
            var result = await _categoryManager.CreateCategoryAsync(categoryCreateDto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }


        [HttpPut("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<GeneralResult<CategoryReadDto>>> Update(int id, CategoryEditDto categoryEditDto)
        {
            if (id != categoryEditDto.Id)
                return BadRequest(GeneralResult<CategoryReadDto>.Fail("Invalid Category Id"));

            var result = await _categoryManager.UpdateCategoryAsync(categoryEditDto);

            if (!result.Success)
            {
                if (result.Message == "Category Not Found")
                    return NotFound(result);

                return BadRequest(result);
            }

            return Ok(result);
        }


        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _categoryManager.DeleteCategoryAsync(id);

            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }
    }
}
