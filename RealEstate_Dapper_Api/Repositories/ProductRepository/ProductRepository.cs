using Dapper;
using RealEstate_Dapper_Api.Dtos.ProductDtos;
using RealEstate_Dapper_Api.Models.DapperContext;

namespace RealEstate_Dapper_Api.Repositories.ProductRepository
{
    public class ProductRepository : IProductRepository
    {
        private readonly Context _context;

        public ProductRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateProduct(CreateProductDto createProductDto)
        {
            string query = @"
                Insert into Product (Title,Price,City,District,CoverImage,Description,Type,CategoryID,Address,Location,CreatedDate,IsApproved,AppUserId) 
                values (@title,@price,@city,@district,@coverImage,@description,@type,@CategoryID,@Address,@Location,@createdDate,@isApproved,@appUserId);
                
                DECLARE @newProductId INT = SCOPE_IDENTITY();
                
                Insert Into ProductDetails (ProductID, RoomCount, BathCount, BedRoomCount, GarageSize, BuiltYear, VideoUrl, ProductSize)
                Values (@newProductId, @roomCount, @bathCount, @bedRoomCount, @garageSize, @builtYear, @videoUrl, @productSize);
            ";


            var parameters = new DynamicParameters();
            parameters.Add("@title", createProductDto.Title);
            parameters.Add("@price", createProductDto.Price);
            parameters.Add("@city", createProductDto.City);
            parameters.Add("@district", createProductDto.District);
            parameters.Add("@coverImage", createProductDto.CoverImage);
            parameters.Add("@description", createProductDto.Description);
            parameters.Add("@type", createProductDto.Type);
            parameters.Add("@CategoryID", createProductDto.CategoryID);
            parameters.Add("@Address", createProductDto.Address);
            parameters.Add("@Location", createProductDto.Location);
            parameters.Add("@createdDate", createProductDto.CreatedDate);
            parameters.Add("@isApproved", createProductDto.IsApproved);
            parameters.Add("@appUserId", createProductDto.AppUserId);
            
            // ProductDetails parameters
            parameters.Add("@roomCount", createProductDto.RoomCount);
            parameters.Add("@bathCount", createProductDto.BathCount);
            parameters.Add("@bedRoomCount", createProductDto.BedRoomCount);
            parameters.Add("@productSize", createProductDto.ProductSize);
            parameters.Add("@garageSize", createProductDto.GarageSize);
            parameters.Add("@builtYear", createProductDto.BuiltYear);
            parameters.Add("@videoUrl", createProductDto.VideoUrl);


            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteProduct(int id)
        {
            string query = "Delete From ProductDetails Where ProductID=@productID; Delete From Product Where ProductID=@productID";
            var parameters = new DynamicParameters();
            parameters.Add("@productID", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultProductDto>> GetAllProductAsync()
        {
            string query = "Select a.*,b.CategoryName From Product as a LEFT JOIN Category as b ON b.CategoryID = a.CategoryID";
           // string query = "Select * From Product";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultProductDto>(query);
                return values.ToList();
            }
        }

        public async Task<List<ResultProductWithCategoryDto>> GetAllProductWithCategoryAsync()
        {
            string query = "Select ProductID,Title,Price,City,District,CategoryName,CoverImage,Description,Address,DealOfTheDay,CreatedDate,IsApproved,AppUserId " +
                "from Product inner join Category on Product.CategoryID=Category.CategoryID where IsApproved = 1";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultProductWithCategoryDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdProductDto> GetIdProduct(int id)
        {
            string query = @"Select p.*, pd.RoomCount, pd.BathCount, pd.BedRoomCount, pd.GarageSize, pd.BuiltYear, pd.VideoUrl, pd.ProductSize,
            c.CategoryName, e.Name as EmployeeName, e.Title as EmployeeTitle, e.Mail as EmployeeMail, e.PhoneNumber as EmployeePhoneNumber, e.ImageUrl as EmployeeImageUrl
            From Product p 
            left join ProductDetails pd on p.ProductID = pd.ProductID 
            inner join Category c on p.CategoryID = c.CategoryID
            inner join Employee e on p.EmployeeID = e.EmployeeID
            Where p.ProductID=@productID";
            var parameters = new DynamicParameters();
            parameters.Add("productID", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdProductDto>(query, parameters);
                return values;
            }
        }

        public async Task<List<ResultProductDto>> GetLast5ProductAsync()
        {
            string query = "Select Top(5) * From Product Where Type='Satilik' Order By ProductID Desc";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultProductDto>(query);
                return values.ToList();
            }
        }


        public async Task<List<ResultProductAdvertListWithCategoryByEmployeeDto>> GetProductAdvertListByEmployeeAsync(int id)
        {
            string query = "Select ProductID,Title,Price,City,District,CategoryName,CoverImage,Description,Address,DealOfTheDay from Product " +
                "inner join Category on Product.CategoryID=Category.CategoryID where EmployeeId=@employeeId";
            var parameters = new DynamicParameters();
            parameters.Add("@employeeId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultProductAdvertListWithCategoryByEmployeeDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task ProductDealOfTheDayStatusChangeToFalse(int id)
        {
            string query = "Update Product Set DealOfTheDay=0 where ProductID=@productID";
            var parameters = new DynamicParameters();
            parameters.Add("@productID", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task ProductDealOfTheDayStatusChangeToTrue(int id)
        {
            string query = "Update Product Set DealOfTheDay=1 where ProductID=@productID";
            var parameters = new DynamicParameters();
            parameters.Add("@productID", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task UpdateProduct(UpdateProductDto updateProductDto)
        {
            string query = @"
                Update Product Set Title=@title,Price=@price, City=@city,District=@district,CoverImage=@coverImage,
                Description=@description,Type=@type,Address=@Address,CategoryID=@CategoryID, Location=@Location,
                CreatedDate=@createdDate, IsApproved=@isApproved, AppUserId=@appUserId
                Where ProductID=@productID;

                IF EXISTS (SELECT 1 FROM ProductDetails WHERE ProductID=@productID)
                BEGIN
                    Update ProductDetails Set RoomCount=@roomCount, BathCount=@bathCount, BedRoomCount=@bedRoomCount, 
                    GarageSize=@garageSize, BuiltYear=@builtYear, VideoUrl=@videoUrl, ProductSize=@productSize
                    Where ProductID=@productID;
                END
                ELSE
                BEGIN
                    Insert Into ProductDetails (ProductID, RoomCount, BathCount, BedRoomCount, GarageSize, BuiltYear, VideoUrl, ProductSize)
                    Values (@productID, @roomCount, @bathCount, @bedRoomCount, @garageSize, @builtYear, @videoUrl, @productSize);
                END";

            var parameters = new DynamicParameters();
            parameters.Add("@title", updateProductDto.Title);
            parameters.Add("@price", updateProductDto.Price);
            parameters.Add("@city", updateProductDto.City);
            parameters.Add("@district", updateProductDto.District);
            parameters.Add("@coverImage", updateProductDto.CoverImage);
            parameters.Add("@description", updateProductDto.Description);
            parameters.Add("@type", updateProductDto.Type);
            parameters.Add("@Address", updateProductDto.Address);
            parameters.Add("@CategoryID", updateProductDto.CategoryID);
            parameters.Add("@Location", updateProductDto.Location);
            parameters.Add("@productID", updateProductDto.ProductID);
            parameters.Add("@createdDate", updateProductDto.CreatedDate);
            parameters.Add("@isApproved", updateProductDto.IsApproved);
            parameters.Add("@appUserId", updateProductDto.AppUserId);
            
            // ProductDetails parameters
            parameters.Add("@roomCount", updateProductDto.RoomCount);
            parameters.Add("@bathCount", updateProductDto.BathCount);
            parameters.Add("@bedRoomCount", updateProductDto.BedRoomCount);
            parameters.Add("@productSize", updateProductDto.ProductSize);
            parameters.Add("@garageSize", updateProductDto.GarageSize);
            parameters.Add("@builtYear", updateProductDto.BuiltYear);
            parameters.Add("@videoUrl", updateProductDto.VideoUrl);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultProductListWithCategoryDto>> GetAllProductsWithFullDetailsAsync()
        {
            string query = "Select Product.ProductID,Product.Price,City,District,Product.Title,CoverImage,Employee.Title as Gorev,Product.Description,Product.Type,Address,ProductDetails.ProductSize,BedRoomCount,ProductDetails.RoomCount,BathCount,Employee.Name,Category.CategoryName,Employee.ImageUrl as EmployeeImageUrl,Product.CreatedDate " +
                           "from Product " +
                           "inner join Category on Product.CategoryID=Category.CategoryID " +
                           "inner join Employee on Product.EmployeeID=Employee.EmployeeID " +
                           "inner join ProductDetails on Product.ProductID=ProductDetails.ProductID;";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultProductListWithCategoryDto>(query);
                return values.ToList();
            }
        }
    }
}

