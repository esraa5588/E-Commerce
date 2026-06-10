using Microsoft.EntityFrameworkCore;

namespace E_Commerce.DAL
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context): base(context)
        {
        }
        public async Task<IEnumerable<Product>> GetAllProductsWithCategoryAsync()
        {
            return await _context
                .Products
                .Include(p => p.Category)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<Product?> GetProductWithCategoryAsync(int ProductId)
        {
            return await _context
                .Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == ProductId);
        }
        public async Task<IEnumerable<Product>> SearchByTitleAsync(string title)
        {
            return await _context.Products
                .Where(p => p.Title.Contains(title))
                .ToListAsync();
        }
    }
}
