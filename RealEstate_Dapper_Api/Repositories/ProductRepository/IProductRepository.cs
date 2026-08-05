using RealEstate_Dapper_Api.Dtos.ProductDtos;

namespace RealEstate_Dapper_Api.Repositories.ProductRepository
{
    public interface IProductRepository
    {
        Task<List<ResultProductDtos>> GetAllProductAsync();
        Task<List<ResultProductAdvertListWithCategoryByEmployeeDto>> GetProductAdvertListByEmployeeAsync(int id);
        Task<List<ResultProductWithCategoryDto>> GetAllProductWithCategoryAsync();

        Task ProductDealOfTheDayStatusChangeToTrue(int id);
        Task ProductDealOfTheDayStatusChangeToFalse(int id);
        Task<List<ResultProductDtos>> GetLast5ProductAsync();
        Task DeleteProduct(int id);
        Task UpdateProduct(UpdateProductDto updateProductDto);
        Task CreateProduct(CreateProductDto createProductDto);
        Task<GetByIdProductDto> GetIdProduct(int id);




    }
}
