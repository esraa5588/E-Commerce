using FluentValidation;
using E_Commerce.Common;
using E_Commerce.DAL;

namespace E_Commerce.BLL
{
    public class CategoryManager : ICategoryManager
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CategoryCreateDto> _validator;
        private readonly IValidator<CategoryEditDto> _validatorE;

        public CategoryManager(IUnitOfWork unitOfWork,IValidator<CategoryCreateDto> validator,IValidator<CategoryEditDto> validatorE)
        {
            _unitOfWork = unitOfWork;
            _validator = validator;
            _validatorE = validatorE;
        }

        public async Task<GeneralResult<IEnumerable<CategoryReadDto>>> GetAllCategoriesAsync()
        {
            var categories = await _unitOfWork.CategoryRepository.GetAllCategoriesWithProductsAsync();
            var result = categories.Select(c =>
                new CategoryReadDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    ImageUrl = c.ImageUrl,
                });

            return GeneralResult<IEnumerable<CategoryReadDto>>.SuccessResult(result);

        }

        /*==================================================*/

        public async Task<GeneralResult<CategoryReadDto?>> GetCategoryByIdAsync(int id)
        {
            var category = await _unitOfWork.CategoryRepository.GetCategoryWithProductsAsync(id);

            if (category == null)
            {
                return GeneralResult<CategoryReadDto?>.NotFound("Category Not Found");
            }

            var result = new CategoryReadDto
            {
                Id = category.Id,
                Name = category.Name,
                ImageUrl = category.ImageUrl,
            };

            return GeneralResult<CategoryReadDto?>.SuccessResult(result);

        }

        /*==================================================*/

        public async Task<GeneralResult<CategoryReadDto>> CreateCategoryAsync(CategoryCreateDto categoryCreateDto)
        {
            var validationResult = await _validator.ValidateAsync(categoryCreateDto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.errors();
                return GeneralResult<CategoryReadDto>.Fail(errors);
            }

            var category = new Category
            {
                Name = categoryCreateDto.Name,
                ImageUrl = categoryCreateDto.ImageUrl,
            };

            _unitOfWork.CategoryRepository.Insert(category);
            await _unitOfWork.SaveChangesAsync();

            var result = new CategoryReadDto
            {
                Id = category.Id,
                Name = category.Name,
                ImageUrl = category.ImageUrl,
            };

            return GeneralResult<CategoryReadDto>.SuccessResult(result);

        }

        /*==================================================*/

        public async Task<GeneralResult<CategoryReadDto>> UpdateCategoryAsync(CategoryEditDto categoryEditDto)
        {
            var validationResult = await _validatorE.ValidateAsync(categoryEditDto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.errors();
                return GeneralResult<CategoryReadDto>.Fail(errors);
            }

            var category = await _unitOfWork.CategoryRepository.GetByIdAsync(categoryEditDto.Id);

            if (category == null)
            {
                return GeneralResult<CategoryReadDto>.NotFound("Category Not Found");
            }

            category.Name = categoryEditDto.Name;
            category.ImageUrl = categoryEditDto.ImageUrl;

            await _unitOfWork.SaveChangesAsync();

            var result = new CategoryReadDto
            {
                Id = category.Id,
                Name = category.Name,
                ImageUrl = category.ImageUrl,
            };

            return GeneralResult<CategoryReadDto>.SuccessResult(result);

        }

        /*==================================================*/

        public async Task<GeneralResult> DeleteCategoryAsync(int id)
        {
            var category = await _unitOfWork.CategoryRepository.GetByIdAsync(id);

            if (category == null)
                return GeneralResult.NotFound("Category Not Found");

            _unitOfWork.CategoryRepository.Delete(category);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.SuccessResult();

        }
    }
}