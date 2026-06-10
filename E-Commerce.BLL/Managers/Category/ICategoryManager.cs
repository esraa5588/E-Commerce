using E_Commerce.Common;

namespace E_Commerce.BLL
{
    public interface ICategoryManager
    {
        public Task<GeneralResult<IEnumerable<CategoryReadDto>>> GetAllCategoriesAsync();
        public Task<GeneralResult<CategoryReadDto?>> GetCategoryByIdAsync(int id);
        public Task<GeneralResult<CategoryReadDto>> CreateCategoryAsync(CategoryCreateDto categoryCreateDto);
        public Task<GeneralResult<CategoryReadDto>> UpdateCategoryAsync(CategoryEditDto categoryEditDto);
        public Task<GeneralResult> DeleteCategoryAsync(int id);
    }
}
