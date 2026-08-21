using Dapper;
using RealEstate_Dapper_Api.Dtos.StatisticsDtos;
using RealEstate_Dapper_Api.Enums;
using RealEstate_Dapper_Api.Models.DapperContext;

namespace RealEstate_Dapper_Api.Repositories.StatisticsRepository
{

    public class StatisticsRepository : IStatisticsRepository
    {
        private readonly Context _context;

        public StatisticsRepository(Context context)
        {
            _context = context;
        }

        public async Task<DashboardStatisticsDto> GetDashboardStatisticsAsync()
        {
            const string query = """
                SELECT
                    (SELECT COUNT(*) FROM Category WHERE CategoryStatus = 1) AS ActiveCategoryCount,
                    (SELECT COUNT(*) FROM AppUser WHERE RoleType = 3 AND IsActive = 1) AS ActiveEmployeeCount,
                    (SELECT ISNULL(AVG(Price), 0)
                     FROM Product INNER JOIN Category ON Product.CategoryID = Category.CategoryID
                     WHERE Type = @rentType) AS AverageProductPriceByRent,
                    (SELECT ISNULL(AVG(Price), 0)
                     FROM Product INNER JOIN Category ON Product.CategoryID = Category.CategoryID
                     WHERE Type = @saleType) AS AverageProductPriceBySale,
                    (SELECT ISNULL(AVG(RoomCount), 0) FROM ProductDetails) AS AverageRoomCount,
                    (SELECT ISNULL((
                        SELECT TOP (1) CategoryName
                        FROM Product INNER JOIN Category ON Product.CategoryID = Category.CategoryID
                        GROUP BY CategoryName
                        ORDER BY COUNT(*) DESC), N'Yok')) AS CategoryNameByMaxProductCount,
                    (SELECT ISNULL((
                        SELECT TOP (1) City
                        FROM Product
                        GROUP BY City
                        ORDER BY COUNT(*) DESC), N'Yok')) AS CityNameByMaxProductCount,
                    (SELECT COUNT(DISTINCT City) FROM Product) AS DifferentCityCount,
                    (SELECT ISNULL((
                        SELECT TOP (1) COALESCE(NULLIF(AppUser.NameSurname, ''), AppUser.Username)
                        FROM Product INNER JOIN AppUser ON Product.AppUserId = AppUser.UserId
                        GROUP BY AppUser.NameSurname, AppUser.Username
                        ORDER BY COUNT(*) DESC), N'Yok')) AS EmployeeNameByMaxProductCount,
                    (SELECT ISNULL((
                        SELECT TOP (1) Price
                        FROM Product
                        ORDER BY ProductID DESC), 0)) AS LastProductPrice,
                    (SELECT ISNULL(CAST((
                        SELECT TOP (1) BuiltYear
                        FROM ProductDetails
                        ORDER BY BuiltYear DESC) AS NVARCHAR(20)), N'')) AS NewestBuildingYear,
                    (SELECT ISNULL(CAST((
                        SELECT TOP (1) BuiltYear
                        FROM ProductDetails
                        WHERE BuiltYear IS NOT NULL AND BuiltYear <> 0
                        ORDER BY BuiltYear ASC) AS NVARCHAR(20)), N'')) AS OldestBuildingYear,
                    (SELECT COUNT(*) FROM Category WHERE CategoryStatus = 0) AS PassiveCategoryCount,
                    (SELECT COUNT(*) FROM Product) AS ProductCount;
                """;

            using var connection = _context.CreateConnection();
            var dashboard = await connection.QuerySingleAsync<DashboardStatisticsDto>(
                query,
                new { rentType = ProductType.Rent, saleType = ProductType.Sale });

            dashboard.CategoryNameByMaxProductCount ??= "Yok";
            dashboard.CityNameByMaxProductCount ??= "Yok";
            dashboard.EmployeeNameByMaxProductCount ??= "Yok";
            dashboard.NewestBuildingYear ??= string.Empty;
            dashboard.OldestBuildingYear ??= string.Empty;

            return dashboard;
        }

        public async Task<int> ActiveCategoryCount()
        {
            string query = "Select Count(*) From Category where CategoryStatus=1";
            using (var connection = _context.CreateConnection())
            {
                var values =  await connection.QueryFirstOrDefaultAsync<int>(query);
                return values;
            }
        }

        public async Task<int> ActiveEmployeeCount()
        {
            string query = "Select Count(*) From AppUser Where RoleType = 3 AND IsActive = 1";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<int>(query);
                return values;
            }
        }

        public async Task<int> ApartmentCount()
        {
            string query = "Select Count(*) From Product where Title like '%daire%'";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<int>(query);
                return values;
            }
        }

        public Task<decimal> AverageProductPriceByRent() =>
            AverageProductPriceByType(ProductType.Rent);

        public Task<decimal> AverageProductPriceBySale() =>
            AverageProductPriceByType(ProductType.Sale);

        private async Task<decimal> AverageProductPriceByType(string type)
        {
            string query = "Select ISNULL(Avg(Price), 0) From Product inner join Category on Product.CategoryID=Category.CategoryID where Type=@type";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<decimal>(query, new { type });
                return values;
            }
        }

        public async Task<int> AverageRoomCount()
        {
            string query = "Select ISNULL(Avg(RoomCount), 0) From ProductDetails";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<int>(query);
                return values;
            }
        }

        public async Task<int> CategoryCount()
        {
            string query = "Select Count(*) From Category ";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<int>(query);
                return values;
            }
        }

        public async Task<string> CategoryNameByMaxProductCount()
        {
            string query = "Select top(1) CategoryName From Product inner join Category on Product.CategoryID=Category.CategoryID Group By CategoryName order by Count(*) Desc ";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<string>(query);
                return values ?? "Yok";
            }
        }

        public async Task<string> CityNameByMaxProductCount()
        {
            string query = "Select top(1) City From Product Group By City order by Count(*) Desc ";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<string>(query);
                return values ?? "Yok";
            }
        }

        public async Task<int> DifferentCityCount()
        {
            string query = "Select Count(Distinct(City)) From Product ";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<int>(query);
                return values;
            }
        }

        public async Task<string> EmployeeNameByMaxProductCount()
        {
            string query = "Select Top(1) COALESCE(NULLIF(AppUser.NameSurname, ''), AppUser.Username) From Product Inner Join AppUser On Product.AppUserId = AppUser.UserId Group By AppUser.NameSurname, AppUser.Username Order By Count(*) Desc";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<string>(query);
                return values ?? "Yok";
            }
        }

        public async Task<decimal> LastProductPrice()
        {
            string query = "Select Top(1) Price From Product Order By ProductID Desc ";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<decimal>(query);
                return values;
            }
        }

        public async Task<string> NewestBuildingYear()
        {
            string query = "Select Top(1) BuiltYear From ProductDetails Order By BuiltYear Desc ";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<string>(query);
                return values ?? string.Empty;
            }
        }

        public async Task<string> OldestBuildingYear()
        {
            string query = "Select Top(1) BuiltYear From ProductDetails Where BuiltYear <> 0 Order By BuiltYear Asc ";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<string>(query);
                return values ?? string.Empty;
            }
        }

        public async Task<int> PassiveCategoryCount()
        {
            string query = "Select Count(*) From Category Where CategoryStatus=0 ";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<int>(query);
                return values;
            }
        }

        public async Task<int> ProductCount()
        {
            string query = "Select Count(*) From Product ";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<int>(query);
                return values;
            }
        }
    }

}

