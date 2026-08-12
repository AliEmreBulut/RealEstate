using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Dtos.ProductDtos;
using RealEstate_Dapper_Api.Repositories.ProductRepository;

namespace RealEstate_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;

        public ProductsController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ProductList([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            
            var values = await _productRepository.GetAllProductAsync(page, pageSize);
            return Ok(values);
        }

        [HttpGet("ResultProductWithSearchList")]
        public async Task<IActionResult> ResultProductWithSearchList([FromQuery] string searchKeyValue = "", [FromQuery] int propertyCategoryId = 0, [FromQuery] string city = "", [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            
            var values = await _productRepository.ResultProductWithSearchList(searchKeyValue, propertyCategoryId, city, page, pageSize);
            return Ok(values);
        }

        [HttpGet("GetFilteredProducts")]
        public async Task<IActionResult> GetFilteredProducts([FromQuery] int? categoryId, [FromQuery] string? type, [FromQuery] string? city, [FromQuery] int? minPrice, [FromQuery] int? maxPrice, [FromQuery] int? roomCount, [FromQuery] int? bathCount, [FromQuery] int? bedRoomCount, [FromQuery] int? minSize, [FromQuery] int? maxSize, [FromQuery] string? heating, [FromQuery] bool? eligibleForCredit, [FromQuery] bool? inSite, [FromQuery] int? builtYear, [FromQuery] bool? masterBathroom, [FromQuery] bool? dressingRoom, [FromQuery] bool? underfloorHeating, [FromQuery] bool? smartHome)
        {
            var values = await _productRepository.GetFilteredProductsAsync(categoryId, type, city, minPrice, maxPrice, roomCount, bathCount, bedRoomCount, minSize, maxSize, heating, eligibleForCredit, inSite, builtYear, masterBathroom, dressingRoom, underfloorHeating, smartHome);
            return Ok(values);
        }

        [HttpGet("GetAllCities")]
        public async Task<IActionResult> GetAllCities()
        {
            var values = await _productRepository.GetAllCitiesAsync();
            return Ok(values);
        }


        [HttpPut("ProductDealOfTheDayStatusChangeToTrue/{id}")]
        public async Task<IActionResult> ProductDealOfTheDayStatusChangeToTrue(int id)
        {
            if (id <= 0) return BadRequest("Geçersiz ID değeri.");
            await _productRepository.ProductDealOfTheDayStatusChangeToTrue(id);
            return Ok("İlan günün fırsatlarına eklendi.");
        }

        [HttpPut("ProductDealOfTheDayStatusChangeToFalse/{id}")]
        public async Task<IActionResult> ProductDealOfTheDayStatusChangeToFalse(int id)
        {
            if (id <= 0) return BadRequest("Geçersiz ID değeri.");
            await _productRepository.ProductDealOfTheDayStatusChangeToFalse(id);
            return Ok("İlan günün fırsatlarından çıkarıldı.");
        }

        [HttpGet("Last5ProductList")]
        public async Task<IActionResult> Last5ProductList()
        {
            var values = await _productRepository.GetLast5ProductAsync();
            return Ok(values);
        }

        [HttpGet("ProductAdvertsListByEmployee/{id}")]
        public async Task<IActionResult> ProductAdvertsListByEmployee(int id)
        {
            var values = await _productRepository.GetProductAdvertListByEmployeeAsync(id);

            return Ok(values);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            if (id <= 0) return BadRequest("Geçersiz ID değeri.");
            await _productRepository.DeleteProduct(id);
            return Ok("Başarıyla silindi.");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto updateProductDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (updateProductDto == null) return BadRequest("Geçersiz veri gönderildi.");
            await _productRepository.UpdateProduct(updateProductDto);
            return Ok("Başarıyla güncellendi.");
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (createProductDto == null) return BadRequest("Geçersiz veri gönderildi.");
            await _productRepository.CreateProduct(createProductDto);
            return Ok("Başarıyla eklendi.");
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var value = await _productRepository.GetIdProduct(id);
            if (value == null) return NotFound("İlgili kayıt bulunamadı.");
            return Ok(value);
        }

        [HttpGet("ProductListWithFullDetails")]
        public async Task<IActionResult> ProductListWithFullDetails()
        {
            var values = await _productRepository.GetAllProductsWithFullDetailsAsync();
            return Ok(values);
        }
    }
}


