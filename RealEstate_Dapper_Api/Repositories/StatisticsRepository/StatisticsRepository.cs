using Dapper;
using RealEstate_Dapper_Api.Dtos.CategoryDtos;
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

        public async Task<decimal> AverageProductPriceByRent()
        {
            string query = "Select ISNULL(Avg(Price), 0) From Product inner join Category on Product.CategoryID=Category.CategoryID where Type='Kiralık'";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<decimal>(query);
                return values;
            }
        }

        public async Task<decimal> AverageProductPriceBySale()
        {
            string query = "Select ISNULL(Avg(Price), 0) From Product inner join Category on Product.CategoryID=Category.CategoryID where Type='Satılık'";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<decimal>(query);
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

        public async Task<int> DefferentCityCount()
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

