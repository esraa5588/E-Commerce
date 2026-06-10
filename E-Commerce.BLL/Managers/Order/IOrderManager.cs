using E_Commerce.Common;

namespace E_Commerce.BLL
{
    public interface IOrderManager
    {
        Task<GeneralResult<OrderDto>> CreateOrderAsync(string userId);
        Task<GeneralResult<IEnumerable<OrderDto>>> GetOrdersAsync(string userId);
        Task<GeneralResult<OrderDto?>> GetOrderByIdAsync(string userId, int id);
    }
}