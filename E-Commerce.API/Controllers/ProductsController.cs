using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using E_Commerce.BLL;
using E_Commerce.Common;

namespace E_Commerce.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductManager _productManager;

        public ProductsController(IProductManager productManager)
        {
            _productManager = productManager;
        }

        [HttpGet]
        public async Task<ActionResult<GeneralResult<IEnumerable<ProductReadDto>>>> GetAllAsync()
        {
            var products = await _productManager.GetAllProductsAsync();
            return Ok(products);
        }


        [HttpGet("{id:int}")]
        public async Task<ActionResult<GeneralResult<ProductReadDto>>> GetByIdAsync(int id)
        {
            var result = await _productManager.GetProductByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

    
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<GeneralResult<ProductReadDto>>> Create(ProductCreateDto productCreateDto)
        {
            var result = await _productManager.CreateProductAsync(productCreateDto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }


        [HttpPut("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<GeneralResult<ProductReadDto>>> Update(int id, ProductEditDto productEditDto)
        {
            if (id != productEditDto.Id)
                return BadRequest(GeneralResult<ProductReadDto>.Fail("Invalid Product Id"));

            var result = await _productManager.UpdateProductAsync(productEditDto);

            if (!result.Success)
            {
                if (result.Message == "Product Not Found" || result.Message == "Category Not Found")
                    return NotFound(result);

                return BadRequest(result);
            }

            return Ok(result);
        }


        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _productManager.DeleteProduct(id);

            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }
    }
}
