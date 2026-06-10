using E_Commerce.Common;

namespace E_Commerce.BLL
{
    public interface IProductManager
    {
        public Task<GeneralResult<IEnumerable<ProductReadDto>>> GetAllProductsAsync();
        public Task<GeneralResult<ProductReadDto?>> GetProductByIdAsync(int id);
        public Task<GeneralResult<ProductReadDto>> CreateProductAsync(ProductCreateDto productCreateDto);
        public Task<GeneralResult<ProductReadDto>> UpdateProductAsync(ProductEditDto productEditDto);
        public Task<GeneralResult> DeleteProduct(int id);
    }
}
