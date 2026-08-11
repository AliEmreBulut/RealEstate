using RealEstate_Dapper_Api.Dtos.ProductDtos;
using RealEstate_Dapper_Api.Dtos;
namespace RealEstate_Dapper_Api.Repositories.ProductRepository
{
    public interface IProductRepository
    {
        Task<PagedResult<ResultProductDto>> GetAllProductAsync(int pageNumber = 1, int pageSize = 10);
        Task<List<ResultProductAdvertListWithCategoryByEmployeeDto>> GetProductAdvertListByEmployeeAsync(int id);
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


    }
}
