using Microsoft.EntityFrameworkCore;

namespace E_Commerce.DAL
{
    public class CartRepository: GenericRepository<Cart>,ICartRepository
    {
        public CartRepository(AppDbContext context) : base(context){ }

        public async Task<Cart?> GetCartByUserIdAsync(string userId)
        {
            return await _context.Carts
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Cart?> GetCartWithItemsAsync(string userId)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }
    }
}