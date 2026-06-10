

using Microsoft.EntityFrameworkCore;

namespace E_Commerce.DAL
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<IEnumerable<Category>> GetAllCategoriesWithProductsAsync()
        {
            return await _context
                .Categories
                .Include(c => c.Products)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<Category?> GetCategoryWithProductsAsync(int CategoryId)
        {
            return await _context
                .Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == CategoryId);
        }
        public async Task<IEnumerable<Category>> SearchByNameAsync(string name)
        {
            return await _context.Categories
                .Where(c => c.Name.Contains(name))
                .ToListAsync();
        }
    }
}
