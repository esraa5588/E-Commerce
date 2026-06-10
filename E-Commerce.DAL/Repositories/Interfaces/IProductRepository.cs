namespace E_Commerce.DAL
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetAllProductsWithCategoryAsync();
        Task<Product?> GetProductWithCategoryAsync(int ProductId);
        Task<IEnumerable<Product>> SearchByTitleAsync(string title);
    }
}
