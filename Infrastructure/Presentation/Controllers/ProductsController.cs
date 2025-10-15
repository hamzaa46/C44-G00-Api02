using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Services.Abstraction.Contracts;
using Shared.Dtos;

namespace Presentation.Controllers
{
        [ApiController]
        [Route("api/[controller]")]
    public class ProductsController(IServiceManager _serviceManager): ControllerBase
    {
        [HttpGet]

        public async Task<ActionResult<IEnumerable<ProductResultDto>>> GetAllProductAsync()
            => Ok( await _serviceManager.productService.GetAllProductAsync());

        [HttpGet("Brands")]
        public async Task<ActionResult<IEnumerable<BrandResultDto>>> GetAllBrandsAsync()
            => Ok(await _serviceManager.productService.GetAllBrandsAsync());

        [HttpGet("Types")]
        public async Task<ActionResult<IEnumerable<ProductResultDto>>> GetAllTypeAsync()
            => Ok(await _serviceManager.productService.GetAllTypeAsync());

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductResultDto>> GetProductByIdAsync(int id)
            => Ok(await _serviceManager.productService.GetProductByIdAsync(id));

    }
}
