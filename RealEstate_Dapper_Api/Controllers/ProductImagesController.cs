using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Repositories.ProductImageRepositories;

namespace RealEstate_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductImagesController : ControllerBase
    {
        private readonly IProductImageRepository _productImageRepository;

        public ProductImagesController(IProductImageRepository productImageRepository)
        {
            _productImageRepository = productImageRepository;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductImageByProductId(int id)
        {
            var values = await _productImageRepository.GetProductImageByProductIdAsync(id);
            return Ok(values);
        }
    }
}

