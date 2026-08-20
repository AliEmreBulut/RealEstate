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
                SELECT Count(*) FROM Category WHERE CategoryStatus = 1;
                SELECT Count(*) FROM AppUser WHERE RoleType = 3 AND IsActive = 1;
                SELECT ISNULL(Avg(Price), 0) FROM Product INNER JOIN Category ON Product.CategoryID = Category.CategoryID WHERE Type = @rentType;
                SELECT ISNULL(Avg(Price), 0) FROM Product INNER JOIN Category ON Product.CategoryID = Category.CategoryID WHERE Type = @saleType;
                SELECT ISNULL(Avg(RoomCount), 0) FROM ProductDetails;
                SELECT TOP(1) CategoryName FROM Product INNER JOIN Category ON Product.CategoryID = Category.CategoryID GROUP BY CategoryName ORDER BY Count(*) DESC;
                SELECT TOP(1) City FROM Product GROUP BY City ORDER BY Count(*) DESC;
                SELECT Count(DISTINCT(City)) FROM Product;
                SELECT TOP(1) COALESCE(NULLIF(AppUser.NameSurname, ''), AppUser.Username) FROM Product INNER JOIN AppUser ON Product.AppUserId = AppUser.UserId GROUP BY AppUser.NameSurname, AppUser.Username ORDER BY Count(*) DESC;
                SELECT TOP(1) Price FROM Product ORDER BY ProductID DESC;
                SELECT TOP(1) BuiltYear FROM ProductDetails ORDER BY BuiltYear DESC;
                SELECT TOP(1) BuiltYear FROM ProductDetails WHERE BuiltYear <> 0 ORDER BY BuiltYear ASC;
                SELECT Count(*) FROM Category WHERE CategoryStatus = 0;
                SELECT Count(*) FROM Product;
                """;

            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(
                query,
                new { rentType = ProductType.Rent, saleType = ProductType.Sale });

            return new DashboardStatisticsDto
            {
                ActiveCategoryCount = await multi.ReadFirstAsync<int>(),
                ActiveEmployeeCount = await multi.ReadFirstAsync<int>(),
                AverageProductPriceByRent = await multi.ReadFirstAsync<decimal>(),
                AverageProductPriceBySale = await multi.ReadFirstAsync<decimal>(),
                AverageRoomCount = await multi.ReadFirstAsync<int>(),
                CategoryNameByMaxProductCount = await multi.ReadFirstAsync<string>() ?? "Yok",
                CityNameByMaxProductCount = await multi.ReadFirstAsync<string>() ?? "Yok",
                DifferentCityCount = await multi.ReadFirstAsync<int>(),
                EmployeeNameByMaxProductCount = await multi.ReadFirstAsync<string>() ?? "Yok",
                LastProductPrice = await multi.ReadFirstAsync<decimal>(),
                NewestBuildingYear = await multi.ReadFirstAsync<string>() ?? string.Empty,
                OldestBuildingYear = await multi.ReadFirstAsync<string>() ?? string.Empty,
                PassiveCategoryCount = await multi.ReadFirstAsync<int>(),
                ProductCount = await multi.ReadFirstAsync<int>()
            };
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

