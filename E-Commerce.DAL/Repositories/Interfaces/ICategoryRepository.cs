namespace E_Commerce.DAL
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<IEnumerable<Category>> GetAllCategoriesWithProductsAsync();
        Task<Category?> GetCategoryWithProductsAsync(int CategoryId);
        Task<IEnumerable<Category>> SearchByNameAsync(string name);
    }
}
