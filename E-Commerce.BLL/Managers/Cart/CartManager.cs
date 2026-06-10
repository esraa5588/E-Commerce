using FluentValidation;
using E_Commerce.Common;
using E_Commerce.DAL;

namespace E_Commerce.BLL
{
    public class CartManager : ICartManager
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<AddToCartDto> _validator;

        public CartManager(IUnitOfWork unitOfWork, IValidator<AddToCartDto> validator)
        {
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task<GeneralResult<CartDto>> GetCartAsync(string userId)
        {
            var cart = await _unitOfWork
                .CartRepository
                .GetCartWithItemsAsync(userId);

            if (cart == null)
                return GeneralResult<CartDto>
                    .NotFound("Cart Not Found");

            //var dto = new CartDto
            //{
            //    Id = cart.Id,

            //    Items = cart.CartItems
            //        .Select(ci => new CartItemDto
            //        {
            //            Id = ci.Id,
            //            ProductId = ci.ProductId,
            //            ProductName = ci.Product!.Title,
            //            Price = ci.Product.Price,
            //            Quantity = ci.Quantity
            //        })
            //        .ToList(),

            //    TotalPrice = cart.CartItems
            //        .Sum(ci => ci.Product!.Price * ci.Quantity)
            //};
            var items = cart.CartItems
           .Select(ci => new CartItemDto
           {
                Id = ci.Id,
                ProductId = ci.ProductId,
                ProductName = ci.Product!.Title,
                Price = ci.Product.Price,
                Quantity = ci.Quantity
          })
           .ToList();

            var cartDto = new CartDto
            {
                Id = cart.Id,
                Items = items,
                TotalPrice = items.Sum(i => i.Total)
            };

            return GeneralResult<CartDto>
                .SuccessResult(cartDto);
        }

        public async Task<GeneralResult> AddToCartAsync(string userId, AddToCartDto dto)
        {
            var validationResult = await _validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.errors();
                return GeneralResult.Fail(errors);
            }

            var product = await _unitOfWork
                .ProductRepository
                .GetByIdAsync(dto.ProductId);

            if (product == null)
            {
                return GeneralResult.NotFound( "Product Not Found");
            }

            if (product.Count < dto.Quantity)
            {
                return GeneralResult.Fail("Insufficient stock");
            }

            var cart = await _unitOfWork
                .CartRepository
                .GetCartWithItemsAsync(userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId
                };

                _unitOfWork
                    .CartRepository
                    .Insert(cart);
            }

            var existingItem =
                cart.CartItems.FirstOrDefault(
                    x => x.ProductId == dto.ProductId);

            if (existingItem != null)
            {
                if (existingItem.Quantity + dto.Quantity > product.Count)
                {
                    return GeneralResult.Fail("Insufficient stock");
                }

                existingItem.Quantity += dto.Quantity;
            }

            else
            {
                cart.CartItems.Add(
                    new CartItem
                    {
                        ProductId = dto.ProductId,
                        Quantity = dto.Quantity
                    });
            }

            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.SuccessResult("Product added to cart successfully");
        }

        public async Task<GeneralResult> RemoveFromCartAsync( string userId, int productId)
        {
            var cart = await _unitOfWork
                .CartRepository
                .GetCartWithItemsAsync(userId);

            if (cart == null)
            {
                return GeneralResult.NotFound("Cart Not Found");
            }

            var item = cart.CartItems
                .FirstOrDefault(
                    x => x.ProductId == productId);

            if (item == null)
            {
                return GeneralResult.NotFound("Item not found in cart");
            }

            cart.CartItems.Remove(item);

            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.SuccessResult("Item removed successfully");
        }

        public async Task<GeneralResult> ClearCartAsync(string userId)
        {
            var cart = await _unitOfWork
                .CartRepository
                .GetCartWithItemsAsync(userId);

            if (cart == null)
            {
                return GeneralResult.NotFound("Cart Not Found");
            }

            cart.CartItems.Clear();
            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.SuccessResult("Cart cleared successfully");

        }
    }
}