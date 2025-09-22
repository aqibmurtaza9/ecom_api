using ecom_api.Entities;
using ecom_api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ecom_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var response = await _productService.GetAllAsync();
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(Product product)
        {
            var response = await _productService.AddAsync(product);
            return Ok(response);
        }
    }
}
