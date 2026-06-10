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
    public class OrdersController : ControllerBase
    {
        private readonly IOrderManager _orderManager;

        public OrdersController(IOrderManager orderManager)
        {
            _orderManager = orderManager;
        }

        [HttpPost]
        public async Task<ActionResult<GeneralResult<OrderDto>>> CreateOrder()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _orderManager.CreateOrderAsync(userId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }


        [HttpGet]
        public async Task<ActionResult<GeneralResult<IEnumerable<OrderDto>>>> GetOrders()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _orderManager.GetOrdersAsync(userId);

            return Ok(result);
        }


        [HttpGet("{id:int}")]
        public async Task<ActionResult<GeneralResult<OrderDto>>> GetOrderById(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _orderManager.GetOrderByIdAsync(userId, id);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }


    }
}