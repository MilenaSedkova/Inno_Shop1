using Microsoft.AspNetCore.Mvc;
using System.Data;
using ProductService.Interfaces;
using ProductService.Models;
using ProductService.DTO;


namespace ProductService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetAllAsync()
        {
            return Ok(await _productService.GetAllAsync());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTO>> GetByIdAsync(long id)
        {
            var foundedProduct = await _productService.GetByIdAsync(id);
            if (foundedProduct == null)
            {
                return NotFound();
            }
            return Ok(foundedProduct);
        }
        [HttpPost]
        public async Task<ActionResult<ProductDTO>> CreateAsync([FromBody] ProductDTO productDTO)
        {
            var newProduct = await _productService.CreateProductAsync(productDTO);
            return Ok(newProduct);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<bool>> UpdateAsync([FromBody] ProductDTO productDTO, long id)
        {
            if (productDTO.Id != id)
            {
                return BadRequest();
            }
            await _productService.UpdateAsync(productDTO);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteAsync(long id)
        {
            var deletedProduct = await _productService.DeleteAsync(id);
            if (!deletedProduct)
            {
                return NotFound();
            }
            return NoContent();
        }
    }



}

