using RealEstate_Dapper_Api.Dtos.ProductDtos;
using RealEstate_Dapper_Api.Dtos;
namespace RealEstate_Dapper_Api.Repositories.ProductRepository
{
    public interface IProductRepository
    {
        Task<PagedResult<ResultProductDto>> GetAllProductAsync(int pageNumber = 1, int pageSize = 10);
        Task<List<ResultProductListWithCategoryDto>> GetProductAdvertListByEmployeeAsync(int id);
        Task<List<ResultProductWithCategoryDto>> GetAllProductWithCategoryAsync();
        Task<PagedResult<ResultProductListWithCategoryDto>> ResultProductWithSearchList(string searchKeyValue, int propertyCategoryId, string city, int pageNumber = 1, int pageSize = 10);
        Task<List<string>> GetAllCitiesAsync();

        Task ProductDealOfTheDayStatusChangeToTrue(int id);
        Task ProductDealOfTheDayStatusChangeToFalse(int id);
        Task<List<ResultProductDto>> GetLast5ProductAsync();
        Task DeleteProduct(int id);
        Task UpdateProduct(UpdateProductDto updateProductDto);
        Task CreateProduct(CreateProductDto createProductDto);
        Task<GetByIdProductDto> GetIdProduct(int id);
        Task<List<ResultProductListWithCategoryDto>> GetAllProductsWithFullDetailsAsync();
        Task<List<ResultProductListWithCategoryDto>> GetFilteredProductsAsync(int? categoryId, string? type, string? city, int? minPrice, int? maxPrice, int? roomCount, int? bathCount, int? bedRoomCount, int? minSize, int? maxSize, string? heating, bool? eligibleForCredit, bool? inSite, int? builtYear, bool? masterBathroom = null, bool? dressingRoom = null, bool? underfloorHeating = null, bool? smartHome = null);


    }
}
