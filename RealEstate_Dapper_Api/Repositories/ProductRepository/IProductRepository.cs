using RealEstate_Dapper_Api.Dtos.ProductDtos;
namespace RealEstate_Dapper_Api.Repositories.ProductRepository
{
    public interface IProductRepository
    {
        Task ProductDealOfTheDayStatusChangeToTrue(int id);
        Task ProductDealOfTheDayStatusChangeToFalse(int id);
        Task DeleteProduct(int id);
        Task UpdateProduct(UpdateProductDto updateProductDto, int changedByUserId);
        Task SetApprovalAsync(int productId, bool isApproved, int changedByUserId);
        Task CreateProduct(CreateProductDto createProductDto);
        Task<GetByIdProductDto?> GetIdProduct(int id, bool approvedOnly = true);
        Task<bool> IsOwnedByAsync(int productId, int userId);
    }
}
