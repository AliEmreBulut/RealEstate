using RealEstate_Dapper_Api.Dtos.ProductDtos;

namespace RealEstate_Dapper_Api.Repositories.FavoriteRepository
{
    public interface IFavoriteRepository
    {
        Task AddFavoriteAsync(int appUserId, int productId);
        Task RemoveFavoriteAsync(int appUserId, int productId);
        Task<bool> IsFavoriteAsync(int appUserId, int productId);
        Task<List<ResultProductListWithCategoryDto>> GetFavoritesByUserIdAsync(int appUserId);
    }
}
