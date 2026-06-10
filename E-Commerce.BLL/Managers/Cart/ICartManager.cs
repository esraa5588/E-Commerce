using E_Commerce.Common;

namespace E_Commerce.BLL
{
    public interface ICartManager
    {
        Task<GeneralResult<CartDto>> GetCartAsync(string userId);
        Task<GeneralResult> AddToCartAsync(string userId, AddToCartDto dto);
        Task<GeneralResult> RemoveFromCartAsync(string userId, int productId);
        Task<GeneralResult> ClearCartAsync(string userId);
    }
}