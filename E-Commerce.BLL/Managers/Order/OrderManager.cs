using E_Commerce.Common;
using E_Commerce.DAL;

namespace E_Commerce.BLL
{
    public class OrderManager : IOrderManager
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GeneralResult<OrderDto>> CreateOrderAsync(string userId)
        {
            var cart = await _unitOfWork
                .CartRepository
                .GetCartWithItemsAsync(userId);

            if (cart == null || !cart.CartItems.Any())
            {
                return GeneralResult<OrderDto>.Fail("Cart is empty");
            }

            var order = new Order
            {
                UserId = userId,
                Status = OrderStatus.Pending
            };

            foreach (var cartItem in cart.CartItems)
            {
                var product = cartItem.Product;

                if (product == null)
                {
                    return GeneralResult<OrderDto>.Fail("Product not found");
                }

                if (product.Count < cartItem.Quantity)
                {
                    return GeneralResult<OrderDto>
                        .Fail($"Insufficient stock for product {product.Title}");
                }

                product.Count -= cartItem.Quantity;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = cartItem.Quantity,
                    Price = product.Price
                });
            }

            order.TotalPrice = order.OrderItems
                .Sum(i => i.Price * i.Quantity);

            var orderItemsDto = cart.CartItems
                           .Select(ci => new OrderItemDto
                           {
                               ProductId = ci.ProductId,
                               ProductName = ci.Product!.Title,
                               Price = ci.Product.Price,
                               Quantity = ci.Quantity
                           })
                           .ToList();

            _unitOfWork.OrderRepository.Insert(order);

            cart.CartItems.Clear();

            await _unitOfWork.SaveChangesAsync();

            var orderDto = new OrderDto
            {
                Id = order.Id,
                TotalPrice = order.TotalPrice,
                Status = order.Status.ToString(),
                CreatedAt = order.CreatedAt,

                //Items = order.OrderItems
                //    .Select(i => new OrderItemDto
                //    {
                //        ProductId = i.ProductId,
                //        ProductName = string.Empty,
                //        Price = i.Price,
                //        Quantity = i.Quantity
                //    })
                //    .ToList()
                Items = orderItemsDto,
            };

            return GeneralResult<OrderDto>.SuccessResult(orderDto, "Order created successfully");
        }

        public async Task<GeneralResult<IEnumerable<OrderDto>>> GetOrdersAsync(string userId)
        {
            var orders = await _unitOfWork
                .OrderRepository
                .GetUserOrdersAsync(userId);
            if (!orders.Any())
            {
                return GeneralResult< IEnumerable<OrderDto>>.NotFound("Orders Not Found");
            }

            var ordersDto = orders
                .Select(order => new OrderDto
                {
                    Id = order.Id,
                    TotalPrice = order.TotalPrice,
                    Status = order.Status.ToString(),
                    CreatedAt = order.CreatedAt,

                    Items = order.OrderItems
                        .Select(item => new OrderItemDto
                        {
                            ProductId = item.ProductId,
                            ProductName = item.Product!.Title,
                            Price = item.Price,
                            Quantity = item.Quantity
                        })
                        .ToList()
                })
                .ToList();

            return GeneralResult<IEnumerable<OrderDto>>.SuccessResult(ordersDto);
        }

        public async Task<GeneralResult<OrderDto?>> GetOrderByIdAsync(string userId, int id)
        {
            var order = await _unitOfWork
                .OrderRepository
                .GetOrderWithItemsAsync(id);

            if (order == null)
            {
                return GeneralResult<OrderDto?>.NotFound("Order Not Found");
            }

            if (order.UserId != userId)
            {
                return GeneralResult<OrderDto?>.NotFound("Order Not Found");
            }

            var orderDto = new OrderDto
            {
                Id = order.Id,
                TotalPrice = order.TotalPrice,
                Status = order.Status.ToString(),
                CreatedAt = order.CreatedAt,

                Items = order.OrderItems
                    .Select(item => new OrderItemDto
                    {
                        ProductId = item.ProductId,
                        ProductName = item.Product!.Title,
                        Price = item.Price,
                        Quantity = item.Quantity
                    })
                    .ToList()
            };

            return GeneralResult<OrderDto?>.SuccessResult(orderDto);

        }
    }
}