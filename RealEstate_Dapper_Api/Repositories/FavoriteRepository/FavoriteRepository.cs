using Dapper;
using Microsoft.Data.SqlClient;
using RealEstate_Dapper_Api.Dtos.ProductDtos;
using RealEstate_Dapper_Api.Models.DapperContext;

namespace RealEstate_Dapper_Api.Repositories.FavoriteRepository
{
    public class FavoriteRepository : IFavoriteRepository
    {
        private readonly Context _context;

        public FavoriteRepository(Context context)
        {
            _context = context;
        }

        public async Task AddFavoriteAsync(int appUserId, int productId)
        {
            const string query = """
                INSERT INTO Favorites (AppUserId, ProductId)
                SELECT @appUserId, @productId
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM Favorites
                    WHERE AppUserId = @appUserId AND ProductId = @productId
                );
                """;

            try
            {
                using var connection = _context.CreateConnection();
                await connection.ExecuteAsync(query, new { appUserId, productId });
            }
            catch (SqlException exception) when (exception.Number is 2601 or 2627)
            {
                // Ayni favori icin es zamanli isteklerde unique constraint son savunma hattidir.
            }
        }

        public async Task RemoveFavoriteAsync(int appUserId, int productId)
        {
            const string query = """
                DELETE FROM Favorites
                WHERE AppUserId = @appUserId AND ProductId = @productId;
                """;

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(query, new { appUserId, productId });
        }

        public async Task<bool> IsFavoriteAsync(int appUserId, int productId)
        {
            const string query = """
                SELECT CASE WHEN EXISTS (
                    SELECT 1
                    FROM Favorites
                    WHERE AppUserId = @appUserId AND ProductId = @productId
                ) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END;
                """;

            using var connection = _context.CreateConnection();
            return await connection.ExecuteScalarAsync<bool>(query, new { appUserId, productId });
        }

        public async Task<List<ResultProductListWithCategoryDto>> GetFavoritesByUserIdAsync(int appUserId)
        {
            const string query = """
                SELECT p.ProductID, p.Title, p.Price, p.City, p.District, p.CoverImage,
                       p.Description, p.Type, p.Address, p.CreatedDate, pd.LivingRoomCount,
                       c.CategoryName, pd.ProductSize, pd.LandArea, pd.BedRoomCount,
                       pd.RoomCount, pd.BathCount, u.NameSurname AS Name, u.Title AS AgentTitle,
                       u.ImageUrl AS EmployeeImageUrl, CAST(1 AS bit) AS IsFavorite
                FROM Favorites f
                INNER JOIN Product p ON p.ProductID = f.ProductId
                LEFT JOIN Category c ON c.CategoryID = p.CategoryID
                LEFT JOIN ProductDetails pd ON pd.ProductID = p.ProductID
                LEFT JOIN AppUser u ON u.UserId = p.AppUserId
                WHERE f.AppUserId = @appUserId
                ORDER BY p.ProductID DESC;
                """;

            using var connection = _context.CreateConnection();
            var values = await connection.QueryAsync<ResultProductListWithCategoryDto>(query, new { appUserId });
            return values.ToList();
        }
    }
}
