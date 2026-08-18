using RealEstate_Dapper_Api.Dtos;
using RealEstate_Dapper_Api.Dtos.ProductDtos;

namespace RealEstate_Dapper_Api.Repositories.ProductRepository;

public interface IProductQueryService
{
    Task<PagedResult<ResultProductDto>> GetAllProductAsync(
        int pageNumber = 1,
        int pageSize = 10,
        bool approvedOnly = true);
    Task<List<ResultProductListWithCategoryDto>> GetProductAdvertListByEmployeeAsync(int id, bool approvedOnly = true);
    Task<List<ResultProductWithCategoryDto>> GetAllProductWithCategoryAsync();
    Task<PagedResult<ResultProductListWithCategoryDto>> ResultProductWithSearchList(
        string searchKeyValue,
        int propertyCategoryId,
        string city,
        int pageNumber = 1,
        int pageSize = 10
    );
    Task<List<string>> GetAllCitiesAsync();
    Task<List<ResultProductDto>> GetLast5ProductAsync();
    Task<List<ResultProductListWithCategoryDto>> GetAllProductsWithFullDetailsAsync();
    Task<List<ResultProductListWithCategoryDto>> GetFilteredProductsAsync(
        int? categoryId,
        string? type,
        string? city,
        int? minPrice,
        int? maxPrice,
        int? roomCount,
        int? bathCount,
        int? bedRoomCount,
        int? minSize,
        int? maxSize,
        string? heating,
        bool? eligibleForCredit,
        bool? inSite,
        int? builtYear,
        bool? masterBathroom = null,
        bool? dressingRoom = null,
        bool? underfloorHeating = null,
        bool? smartHome = null
    );
}
