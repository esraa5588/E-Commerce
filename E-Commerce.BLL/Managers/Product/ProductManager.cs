using FluentValidation;
using E_Commerce.Common;
using E_Commerce.DAL;

namespace E_Commerce.BLL
{ 
    public class ProductManager : IProductManager
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<ProductCreateDto> _validator;
        private readonly IValidator<ProductEditDto> _validatorE;

        public ProductManager(IUnitOfWork unitOfWork, IValidator<ProductCreateDto> validator, IValidator<ProductEditDto> validatorE)
        {
            _unitOfWork = unitOfWork;
            _validator = validator;
            _validatorE = validatorE;
        }

        public async Task<GeneralResult<IEnumerable<ProductReadDto>>> GetAllProductsAsync()
        {
           var products = await _unitOfWork.ProductRepository.GetAllProductsWithCategoryAsync();
           var productReadDto = products.Select(p => new ProductReadDto
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                Price = p.Price,
                Count = p.Count,
                ImageUrl = p.ImageUrl,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name
            }).ToList();
            return GeneralResult<IEnumerable<ProductReadDto>>.SuccessResult(productReadDto);
        }

        /*==================================================*/

        public async Task<GeneralResult<ProductReadDto?>> GetProductByIdAsync(int id)
        {
          var product = await _unitOfWork.ProductRepository.GetProductWithCategoryAsync(id);
 
          if (product == null)
          {
            return GeneralResult<ProductReadDto?>.NotFound("Product Not Found");
          }

            var productReadDto = new ProductReadDto
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                Price = product.Price,
                Count = product.Count,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.Name
            };

            return GeneralResult<ProductReadDto?>.SuccessResult(productReadDto);

        }

        /*==================================================*/

        public async Task<GeneralResult<ProductReadDto>> CreateProductAsync(ProductCreateDto productCreateDto)
        {
            var validationResult = await _validator.ValidateAsync(productCreateDto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.errors();
                return GeneralResult<ProductReadDto>.Fail(errors);
            }
            var category = await _unitOfWork.CategoryRepository.GetByIdAsync(productCreateDto.CategoryId);
            if (category == null)
            {
                return GeneralResult<ProductReadDto>.NotFound("Category Not Found");
            }
            var product = new Product
            {
                Title = productCreateDto.Title,
                Description = productCreateDto.Description,
                Price = productCreateDto.Price,
                Count = productCreateDto.Count,
                ImageUrl = productCreateDto.ImageUrl,
                CategoryId = productCreateDto.CategoryId,
            };

            _unitOfWork.ProductRepository.Insert(product);
            await _unitOfWork.SaveChangesAsync();

            var productReadDto = new ProductReadDto
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                Price = product.Price,
                Count = product.Count,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = category.Name,
            };

            return GeneralResult<ProductReadDto>.SuccessResult(productReadDto);

        }

        /*==================================================*/

        public async Task<GeneralResult<ProductReadDto>> UpdateProductAsync(ProductEditDto productEditDto)
        {
            var validationResult = await _validatorE.ValidateAsync(productEditDto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.errors();
                return GeneralResult<ProductReadDto>.Fail(errors);
            }

            var product = await _unitOfWork.ProductRepository.GetByIdAsync(productEditDto.Id);

            if (product == null)
            {
                return GeneralResult<ProductReadDto>.NotFound("Product Not Found");
            }

            var category = await _unitOfWork.CategoryRepository.GetByIdAsync(productEditDto.CategoryId);

            if (category == null)
            {
                return GeneralResult<ProductReadDto>.NotFound("Category Not Found");
            }

            product.Title = productEditDto.Title;
            product.Description = productEditDto.Description;
            product.Price = productEditDto.Price;
            product.Count = productEditDto.Count;
            product.ImageUrl = productEditDto.ImageUrl;
            product.CategoryId = productEditDto.CategoryId;

            await _unitOfWork.SaveChangesAsync();

            var productReadDto = new ProductReadDto
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                Price = product.Price,
                Count = product.Count,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = category.Name,
            };

            return GeneralResult<ProductReadDto>.SuccessResult(productReadDto);
        }

        /*==================================================*/

        public async Task<GeneralResult> DeleteProduct(int id)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdAsync(id);

            if (product == null)
                return GeneralResult.NotFound("Product Not Found");

            _unitOfWork.ProductRepository.Delete(product);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.SuccessResult();

        }
    }
}