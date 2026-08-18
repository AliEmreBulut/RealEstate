using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Dtos.ProductDtos;
using RealEstate_Dapper_Api.Repositories.ProductRepository;
using System.Security.Claims;

namespace RealEstate_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly IProductQueryService _productQueryService;

        public ProductsController(
            IProductRepository productRepository,
            IProductQueryService productQueryService
        )
        {
            _productRepository = productRepository;
            _productQueryService = productQueryService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ProductList([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            
            var values = await _productQueryService.GetAllProductAsync(page, pageSize, approvedOnly: true);
            return Ok(values);
        }

        [HttpGet("Admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ProductAdminList([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            return Ok(await _productQueryService.GetAllProductAsync(page, pageSize, approvedOnly: false));
        }

        [HttpGet("ProductListWithCategory")]
        [AllowAnonymous]
        public async Task<IActionResult> ProductListWithCategory()
        {
            var values = await _productQueryService.GetAllProductWithCategoryAsync();
            return Ok(values);
        }

        [HttpGet("ResultProductWithSearchList")]
        [AllowAnonymous]
        public async Task<IActionResult> ResultProductWithSearchList([FromQuery] string searchKeyValue = "", [FromQuery] int propertyCategoryId = 0, [FromQuery] string city = "", [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            
            var values = await _productQueryService.ResultProductWithSearchList(searchKeyValue, propertyCategoryId, city, page, pageSize);
            return Ok(values);
        }

        [HttpGet("GetFilteredProducts")]
        [AllowAnonymous]
        public async Task<IActionResult> GetFilteredProducts([FromQuery] int? categoryId, [FromQuery] string? type, [FromQuery] string? city, [FromQuery] int? minPrice, [FromQuery] int? maxPrice, [FromQuery] int? roomCount, [FromQuery] int? bathCount, [FromQuery] int? bedRoomCount, [FromQuery] int? minSize, [FromQuery] int? maxSize, [FromQuery] string? heating, [FromQuery] bool? eligibleForCredit, [FromQuery] bool? inSite, [FromQuery] int? builtYear, [FromQuery] bool? masterBathroom, [FromQuery] bool? dressingRoom, [FromQuery] bool? underfloorHeating, [FromQuery] bool? smartHome)
        {
            var values = await _productQueryService.GetFilteredProductsAsync(categoryId, type, city, minPrice, maxPrice, roomCount, bathCount, bedRoomCount, minSize, maxSize, heating, eligibleForCredit, inSite, builtYear, masterBathroom, dressingRoom, underfloorHeating, smartHome);
            return Ok(values);
        }

        [HttpGet("GetAllCities")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllCities()
        {
            var values = await _productQueryService.GetAllCitiesAsync();
            return Ok(values);
        }


        [HttpPut("ProductDealOfTheDayStatusChangeToTrue/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ProductDealOfTheDayStatusChangeToTrue(int id)
        {
            if (id <= 0) return BadRequest("Geçersiz ID değeri.");
            await _productRepository.ProductDealOfTheDayStatusChangeToTrue(id);
            return Ok("İlan günün fırsatlarına eklendi.");
        }

        [HttpPut("ProductDealOfTheDayStatusChangeToFalse/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ProductDealOfTheDayStatusChangeToFalse(int id)
        {
            if (id <= 0) return BadRequest("Geçersiz ID değeri.");
            await _productRepository.ProductDealOfTheDayStatusChangeToFalse(id);
            return Ok("İlan günün fırsatlarından çıkarıldı.");
        }

        [HttpGet("Last5ProductList")]
        [AllowAnonymous]
        public async Task<IActionResult> Last5ProductList()
        {
            var values = await _productQueryService.GetLast5ProductAsync();
            return Ok(values);
        }

        [HttpGet("ProductAdvertsListByEmployee/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> ProductAdvertsListByEmployee(int id)
        {
            var values = await _productQueryService.GetProductAdvertListByEmployeeAsync(id, approvedOnly: true);

            return Ok(values);
        }

        [HttpGet("Mine")]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> MyProductAdverts()
        {
            if (!TryGetCurrentUserId(out var userId)) return Unauthorized();
            return Ok(await _productQueryService.GetProductAdvertListByEmployeeAsync(userId, approvedOnly: false));
        }

        [HttpPost("Mine")]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> CreateMyProduct(CreateProductDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (!TryGetCurrentUserId(out var userId)) return Unauthorized();
            dto.AppUserId = userId;
            dto.IsApproved = false;
            await _productRepository.CreateProduct(dto);
            return Ok("İlan taslak olarak oluşturuldu ve admin onayına gönderildi.");
        }

        [HttpPut("Mine")]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> UpdateMyProduct(UpdateProductDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (!TryGetCurrentUserId(out var userId)) return Unauthorized();
            if (!await _productRepository.IsOwnedByAsync(dto.ProductID, userId)) return Forbid();
            dto.AppUserId = userId;
            dto.IsApproved = false;
            dto.DealOfTheDay = false;
            await _productRepository.UpdateProduct(dto, userId);
            return Ok("İlan güncellendi ve yeniden admin onayına gönderildi.");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            if (id <= 0) return BadRequest("Geçersiz ID değeri.");
            await _productRepository.DeleteProduct(id);
            return Ok("Başarıyla silindi.");
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto updateProductDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (updateProductDto == null) return BadRequest("Geçersiz veri gönderildi.");
            if (!TryGetCurrentUserId(out var changedByUserId)) return Unauthorized();
            await _productRepository.UpdateProduct(updateProductDto, changedByUserId);
            return Ok("Başarıyla güncellendi.");
        }

        [HttpPut("{id}/approval")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetApproval(int id, UpdateProductApprovalDto dto)
        {
            if (id <= 0) return BadRequest("Geçersiz ilan numarası.");
            if (!TryGetCurrentUserId(out var changedByUserId)) return Unauthorized();

            try
            {
                await _productRepository.SetApprovalAsync(id, dto.IsApproved, changedByUserId);
                return Ok(dto.IsApproved ? "İlan yayına alındı." : "İlan yayından kaldırıldı.");
            }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
            catch (InvalidOperationException ex) { return Conflict(ex.Message); }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (createProductDto == null) return BadRequest("Geçersiz veri gönderildi.");
            await _productRepository.CreateProduct(createProductDto);
            return Ok("Başarıyla eklendi.");
        }

        private bool TryGetCurrentUserId(out int userId)
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out userId);
        }
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetProductById(int id)
        {
            var canViewDraft = User.IsInRole("Admin");
            if (!canViewDraft && User.IsInRole("Agent") && TryGetCurrentUserId(out var userId))
                canViewDraft = await _productRepository.IsOwnedByAsync(id, userId);

            var value = await _productRepository.GetIdProduct(id, approvedOnly: !canViewDraft);
            if (value == null) return NotFound("İlgili kayıt bulunamadı.");
            return Ok(value);
        }

        [HttpGet("ProductListWithFullDetails")]
        [AllowAnonymous]
        public async Task<IActionResult> ProductListWithFullDetails()
        {
            var values = await _productQueryService.GetAllProductsWithFullDetailsAsync();
            return Ok(values);
        }
    }
}
