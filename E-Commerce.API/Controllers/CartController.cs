using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using E_Commerce.BLL;
using E_Commerce.Common;

namespace E_Commerce.API
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartManager _cartManager;

        public CartController(ICartManager cartManager)
        {
            _cartManager = cartManager;
        }

        [HttpGet]
        public async Task<ActionResult<GeneralResult<CartDto>>> GetCart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _cartManager.GetCartAsync(userId);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }


        [HttpPost]
        public async Task<ActionResult<GeneralResult>> AddToCart(AddToCartDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _cartManager.AddToCartAsync(userId, dto);

            if (!result.Success)
            {
                if (result.Message == "Product Not Found")
                    return NotFound(result);

                return BadRequest(result);
            }

            return Ok(result);
        }


        [HttpDelete("{productId:int}")]
        public async Task<ActionResult<GeneralResult>> RemoveFromCart(int productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _cartManager.RemoveFromCartAsync(userId, productId);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }


        [HttpDelete("clear")]
        public async Task<ActionResult<GeneralResult>> ClearCart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _cartManager.ClearCartAsync(userId);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }


    }
}