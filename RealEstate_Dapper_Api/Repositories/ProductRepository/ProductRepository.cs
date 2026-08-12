using Dapper;
using RealEstate_Dapper_Api.Dtos.ProductDtos;
using RealEstate_Dapper_Api.Models.DapperContext;
using RealEstate_Dapper_Api.Dtos;
using System.Data;
namespace RealEstate_Dapper_Api.Repositories.ProductRepository
{
    public class ProductRepository : IProductRepository
    {
        private readonly Context _context;

        private static bool _columnsEnsured = false;
        public ProductRepository(Context context)
        {
            _context = context;
            EnsureColumnsExist();
        }

        private void EnsureColumnsExist()
        {
            if (_columnsEnsured) return;
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    string sql = @"
                        IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ProductDetails' AND COLUMN_NAME = 'MasterBathroom')
                            ALTER TABLE ProductDetails ADD MasterBathroom BIT NULL;
                        IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ProductDetails' AND COLUMN_NAME = 'DressingRoom')
                            ALTER TABLE ProductDetails ADD DressingRoom BIT NULL;
                        IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ProductDetails' AND COLUMN_NAME = 'UnderfloorHeating')
                            ALTER TABLE ProductDetails ADD UnderfloorHeating BIT NULL;
                        IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ProductDetails' AND COLUMN_NAME = 'SmartHome')
                            ALTER TABLE ProductDetails ADD SmartHome BIT NULL;
                    ";
                    connection.Execute(sql);
                    _columnsEnsured = true;
                }
            }
            catch (Exception) { }
        }

        public async Task CreateProduct(CreateProductDto createProductDto)
        {
            string portfolioNo = "P" + new Random().Next(10000000, 99999999).ToString();
            if (createProductDto.CreatedDate == default(DateTime))
                createProductDto.CreatedDate = DateTime.Now;

            string queryProduct = @"
                Insert into Product (Title,Price,City,District,CoverImage,Description,Type,CategoryID,EmployeeID,Address,Location,CreatedDate,IsApproved,AppUserId,LivingRoomCount,PortfolioNo) 
                values (@title,@price,@city,@district,@coverImage,@description,@type,@CategoryID,@employeeID,@Address,@Location,@createdDate,@isApproved,@appUserId,@livingRoomCount,@portfolioNo);
                SELECT CAST(SCOPE_IDENTITY() as int);
            ";

            string queryDetails = @"
                Insert Into ProductDetails (ProductID, RoomCount, BathCount, BedRoomCount, GarageSize, BuiltYear, VideoUrl, ProductSize,
                Heating, Floor, TotalFloors, Balcony, Elevator, InSite, EligibleForCredit, MasterBathroom, DressingRoom, UnderfloorHeating, SmartHome, DeedStatus, StructureStatus, LandArea, Ada, Parsel, Emsal, Gabari, CommercialType, StructureType)
                Values (@productID, @roomCount, @bathCount, @bedRoomCount, @garageSize, @builtYear, @videoUrl, @productSize,
                @heating, @floor, @totalFloors, @balcony, @elevator, @inSite, @eligibleForCredit, @masterBathroom, @dressingRoom, @underfloorHeating, @smartHome, @deedStatus, @structureStatus, @landArea, @ada, @parsel, @emsal, @gabari, @commercialType, @structureType);
            ";

            string queryImage = "Insert Into ProductImage (ImageUrl, ProductID) Values (@imageUrl, @productID);";

            using (var connection = _context.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var parameters = new DynamicParameters();
                        parameters.Add("@title", createProductDto.Title);
                        parameters.Add("@price", createProductDto.Price);
                        parameters.Add("@city", createProductDto.City);
                        parameters.Add("@district", createProductDto.District);
                        parameters.Add("@coverImage", createProductDto.CoverImage);
                        parameters.Add("@description", createProductDto.Description);
                        parameters.Add("@type", createProductDto.Type);
                        parameters.Add("@CategoryID", createProductDto.CategoryID);
                        parameters.Add("@employeeID", createProductDto.EmployeeID > 0 ? createProductDto.EmployeeID : (object)DBNull.Value);
                        parameters.Add("@Address", createProductDto.Address);
                        parameters.Add("@Location", createProductDto.Location);
                        parameters.Add("@createdDate", createProductDto.CreatedDate);
                        parameters.Add("@isApproved", createProductDto.IsApproved);
                        parameters.Add("@appUserId", createProductDto.AppUserId);
                        parameters.Add("@livingRoomCount", createProductDto.LivingRoomCount);
                        parameters.Add("@portfolioNo", portfolioNo);

                        int newProductId = await connection.QuerySingleAsync<int>(queryProduct, parameters, transaction);

                        var detailParams = new DynamicParameters();
                        detailParams.Add("@productID", newProductId);
                        detailParams.Add("@roomCount", createProductDto.RoomCount);
                        detailParams.Add("@bathCount", createProductDto.BathCount);
                        detailParams.Add("@bedRoomCount", createProductDto.BedRoomCount);
                        detailParams.Add("@productSize", createProductDto.ProductSize);
                        detailParams.Add("@garageSize", createProductDto.GarageSize);
                        detailParams.Add("@builtYear", createProductDto.BuiltYear);
                        detailParams.Add("@videoUrl", createProductDto.VideoUrl);
                        
                        detailParams.Add("@heating", createProductDto.Heating);
                        detailParams.Add("@floor", createProductDto.Floor);
                        detailParams.Add("@totalFloors", createProductDto.TotalFloors);
                        detailParams.Add("@balcony", createProductDto.Balcony);
                        detailParams.Add("@elevator", createProductDto.Elevator);
                        detailParams.Add("@inSite", createProductDto.InSite);
                        detailParams.Add("@eligibleForCredit", createProductDto.EligibleForCredit);
                        detailParams.Add("@masterBathroom", createProductDto.MasterBathroom);
                        detailParams.Add("@dressingRoom", createProductDto.DressingRoom);
                        detailParams.Add("@underfloorHeating", createProductDto.UnderfloorHeating);
                        detailParams.Add("@smartHome", createProductDto.SmartHome);
                        detailParams.Add("@deedStatus", createProductDto.DeedStatus);
                        detailParams.Add("@structureStatus", createProductDto.StructureStatus);
                        detailParams.Add("@landArea", createProductDto.LandArea);
                        detailParams.Add("@ada", createProductDto.Ada);
                        detailParams.Add("@parsel", createProductDto.Parsel);
                        detailParams.Add("@emsal", createProductDto.Emsal);
                        detailParams.Add("@gabari", createProductDto.Gabari);
                        detailParams.Add("@commercialType", createProductDto.CommercialType);
                        detailParams.Add("@structureType", createProductDto.StructureType);

                        await connection.ExecuteAsync(queryDetails, detailParams, transaction);

                        if (createProductDto.Images != null && createProductDto.Images.Any())
                        {
                            foreach (var imageUrl in createProductDto.Images)
                            {
                                if(!string.IsNullOrWhiteSpace(imageUrl))
                                {
                                    var imgParams = new DynamicParameters();
                                    imgParams.Add("@imageUrl", imageUrl);
                                    imgParams.Add("@productID", newProductId);
                                    await connection.ExecuteAsync(queryImage, imgParams, transaction);
                                }
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task DeleteProduct(int id)
        {
            using (var connection = _context.CreateConnection())
            {
                connection.Open();
                using(var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var parameters = new DynamicParameters();
                        parameters.Add("@productID", id);
                        await connection.ExecuteAsync("Delete From ProductImage Where ProductID=@productID", parameters, transaction);
                        await connection.ExecuteAsync("Delete From ProductDetails Where ProductID=@productID", parameters, transaction);
                        await connection.ExecuteAsync("Delete From Product Where ProductID=@productID", parameters, transaction);
                        transaction.Commit();
                    }
                    catch(Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task<PagedResult<ResultProductDto>> GetAllProductAsync(int pageNumber = 1, int pageSize = 10)
        {
            string query = @"
                SELECT COUNT(*) FROM Product;
                SELECT a.ProductID, a.Title, a.Price, a.City, a.District, a.CoverImage, a.Type, a.Address, a.Description, a.CategoryID, a.CreatedDate, a.IsApproved, a.AppUserId, a.PortfolioNo, b.CategoryName, e.Name AS EmployeeName, e.ImageUrl AS EmployeeImageUrl 
                FROM Product as a 
                LEFT JOIN Category as b ON b.CategoryID = a.CategoryID
                LEFT JOIN Employee as e ON e.EmployeeID = a.EmployeeID
                ORDER BY a.ProductID DESC
                OFFSET (@pageNumber - 1) * @pageSize ROWS FETCH NEXT @pageSize ROWS ONLY;
            ";

            var parameters = new DynamicParameters();
            parameters.Add("@pageNumber", pageNumber);
            parameters.Add("@pageSize", pageSize);

            using (var connection = _context.CreateConnection())
            {
                using (var multi = await connection.QueryMultipleAsync(query, parameters))
                {
                    var totalCount = await multi.ReadFirstAsync<int>();
                    var items = (await multi.ReadAsync<ResultProductDto>()).ToList();

                    return new PagedResult<ResultProductDto>
                    {
                        Items = items,
                        TotalCount = totalCount,
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    };
                }
            }
        }

        public async Task<PagedResult<ResultProductListWithCategoryDto>> ResultProductWithSearchList(string searchKeyValue, int propertyCategoryId, string city, int pageNumber = 1, int pageSize = 10)
        {
            var parameters = new DynamicParameters();
            
            string whereClause = "WHERE a.IsApproved = 1 ";
            
            if (!string.IsNullOrWhiteSpace(searchKeyValue) && searchKeyValue.Trim().Length >= 3)
            {
                whereClause += "AND (a.Title LIKE @search OR a.Description LIKE @search OR a.City LIKE @search OR a.District LIKE @search OR a.Address LIKE @search OR a.Type LIKE @search) ";
                parameters.Add("@search", "%" + searchKeyValue.Trim() + "%");
            }
            if (propertyCategoryId > 0)
            {
                whereClause += "AND a.CategoryID = @categoryId ";
                parameters.Add("@categoryId", propertyCategoryId);
            }
            if (!string.IsNullOrEmpty(city))
            {
                whereClause += "AND a.City = @city ";
                parameters.Add("@city", city);
            }

            string query = $@"
                SELECT COUNT(*) 
                FROM Product as a 
                LEFT JOIN ProductDetails as pd ON pd.ProductID = a.ProductID
                {whereClause};

                SELECT a.ProductID, a.Price, a.City, a.District, a.Title, a.CoverImage, e.Title as Gorev, a.Description, a.Type, a.Address, pd.ProductSize, pd.LandArea, pd.BedRoomCount, pd.RoomCount, pd.BathCount, a.LivingRoomCount, e.Name, b.CategoryName, e.ImageUrl as EmployeeImageUrl, a.CreatedDate, a.PortfolioNo 
                FROM Product as a 
                LEFT JOIN Category as b ON b.CategoryID = a.CategoryID
                LEFT JOIN ProductDetails as pd ON pd.ProductID = a.ProductID
                LEFT JOIN Employee as e ON a.EmployeeID = e.EmployeeID
                {whereClause}
                ORDER BY a.ProductID DESC
                OFFSET (@pageNumber - 1) * @pageSize ROWS FETCH NEXT @pageSize ROWS ONLY;
            ";

            parameters.Add("@pageNumber", pageNumber);
            parameters.Add("@pageSize", pageSize);

            using (var connection = _context.CreateConnection())
            {
                using (var multi = await connection.QueryMultipleAsync(query, parameters))
                {
                    var totalCount = await multi.ReadFirstAsync<int>();
                    var items = (await multi.ReadAsync<ResultProductListWithCategoryDto>()).ToList();
                    
                    foreach(var item in items)
                    {
                        item.Features = new List<PropertyFeature>();
                        
                        if (item.ProductSize.HasValue) item.Features.Add(new PropertyFeature { Title = "Metrekare", Value = item.ProductSize + " m²", Icon = "fa-expand" });
                        
                        if (item.RoomCount.HasValue) {
                            string rVal = item.LivingRoomCount.HasValue ? item.RoomCount.ToString() + "+" + item.LivingRoomCount.ToString() : item.RoomCount.ToString();
                            item.Features.Add(new PropertyFeature { Title = "Oda Sayısı", Value = rVal, Icon = "fa-bed" });
                        }
                        
                        if (item.BathCount.HasValue && item.BathCount > 0) item.Features.Add(new PropertyFeature { Title = "Banyo", Value = item.BathCount.ToString(), Icon = "fa-bath" });
                    }

                    return new PagedResult<ResultProductListWithCategoryDto>
                    {
                        Items = items,
                        TotalCount = totalCount,
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    };
                }
            }
        }

        public async Task<List<string>> GetAllCitiesAsync()
        {
            string query = "Select Distinct City From Product Where IsApproved=1 AND City IS NOT NULL AND City != '' Order By City";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<string>(query);
                return values.ToList();
            }
        }

        public async Task<List<ResultProductWithCategoryDto>> GetAllProductWithCategoryAsync()
        {
            string query = "Select ProductID,Title,Price,City,District,CategoryName,CoverImage,Description,Address,DealOfTheDay,CreatedDate,IsApproved,AppUserId,PortfolioNo " +
                "from Product inner join Category on Product.CategoryID=Category.CategoryID where IsApproved = 1";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultProductWithCategoryDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdProductDto> GetIdProduct(int id)
        {
            string query = @"Select p.*, p.LivingRoomCount, pd.RoomCount, pd.BathCount, pd.BedRoomCount, pd.GarageSize, pd.BuiltYear, pd.VideoUrl, pd.ProductSize,
            pd.Heating, pd.Floor, pd.TotalFloors, pd.Balcony, pd.Elevator, pd.InSite, pd.EligibleForCredit, pd.DeedStatus, pd.StructureStatus, 
            pd.LandArea, pd.Ada, pd.Parsel, pd.Emsal, pd.Gabari, pd.CommercialType, pd.StructureType,
            c.CategoryName, e.Name as EmployeeName, e.Title as EmployeeTitle, e.Mail as EmployeeMail, e.PhoneNumber as EmployeePhoneNumber, e.ImageUrl as EmployeeImageUrl
            From Product p 
            left join ProductDetails pd on p.ProductID = pd.ProductID 
            inner join Category c on p.CategoryID = c.CategoryID
            left join Employee e on p.EmployeeID = e.EmployeeID
            Where p.ProductID=@productID";
            var parameters = new DynamicParameters();
            parameters.Add("productID", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdProductDto>(query, parameters);
                
                if (values != null)
                {
                    var images = await connection.QueryAsync<string>("Select ImageUrl From ProductImage Where ProductID=@productID", parameters);
                    values.Images = images.ToList();

                                        values.Features = new List<PropertyFeature>();
                    
                    if (values.ProductSize.HasValue) values.Features.Add(new PropertyFeature { Title = "Net Metrekare", Value = values.ProductSize + " m²", Icon = "fa-expand" });
                    if (values.LandArea.HasValue) values.Features.Add(new PropertyFeature { Title = "Arsa Alanı", Value = values.LandArea + " m²", Icon = "fa-tree" });
                    
                    if (values.RoomCount.HasValue) {
                        string rVal = values.LivingRoomCount.HasValue ? values.RoomCount.ToString() + "+" + values.LivingRoomCount.ToString() : values.RoomCount.ToString();
                        values.Features.Add(new PropertyFeature { Title = "Oda Sayısı", Value = rVal, Icon = "fa-bed" });
                    }
                    
                    if (values.BathCount.HasValue && values.BathCount > 0) values.Features.Add(new PropertyFeature { Title = "Banyo Sayısı", Value = values.BathCount.ToString(), Icon = "fa-bath" });
                    
                    if (!string.IsNullOrEmpty(values.Floor)) values.Features.Add(new PropertyFeature { Title = "Bulunduğu Kat", Value = values.Floor, Icon = "fa-building" });
                    if (values.TotalFloors.HasValue) values.Features.Add(new PropertyFeature { Title = "Kat Sayısı", Value = values.TotalFloors.ToString(), Icon = "fa-building-o" });
                    if (!string.IsNullOrEmpty(values.Heating)) values.Features.Add(new PropertyFeature { Title = "Isıtma", Value = values.Heating, Icon = "fa-fire" });
                    
                    if (values.Balcony == true) values.Features.Add(new PropertyFeature { Title = "Balkon", Value = "Var", Icon = "fa-columns" });
                    if (values.Elevator == true) values.Features.Add(new PropertyFeature { Title = "Asansör", Value = "Var", Icon = "fa-chevron-circle-up" });
                    if (values.InSite == true) values.Features.Add(new PropertyFeature { Title = "Site İçerisinde", Value = "Evet", Icon = "fa-sitemap" });
                    if (values.MasterBathroom == true) values.Features.Add(new PropertyFeature { Title = "Ebeveyn Banyosu", Value = "Var", Icon = "fa-bath" });
                    if (values.DressingRoom == true) values.Features.Add(new PropertyFeature { Title = "Giyinme Odası", Value = "Var", Icon = "fa-tag" });
                    if (values.UnderfloorHeating == true) values.Features.Add(new PropertyFeature { Title = "Yerden Isıtma", Value = "Var", Icon = "fa-fire" });
                    if (values.SmartHome == true) values.Features.Add(new PropertyFeature { Title = "Akıllı Ev Sistemi", Value = "Var", Icon = "fa-mobile" });
                    
                    if (!string.IsNullOrEmpty(values.GarageSize)) values.Features.Add(new PropertyFeature { Title = "Garaj", Value = values.GarageSize, Icon = "fa-car" });
                    if (values.BuiltYear.HasValue) values.Features.Add(new PropertyFeature { Title = "Yapım Yılı", Value = values.BuiltYear.ToString(), Icon = "fa-calendar" });
                    if (!string.IsNullOrEmpty(values.StructureStatus)) values.Features.Add(new PropertyFeature { Title = "Yapı Durumu", Value = values.StructureStatus, Icon = "fa-check-circle" });
                    if (values.EligibleForCredit == true) values.Features.Add(new PropertyFeature { Title = "Krediye Uygun", Value = "Evet", Icon = "fa-credit-card" });
                    
                    if (!string.IsNullOrEmpty(values.DeedStatus)) values.Features.Add(new PropertyFeature { Title = "Tapu Durumu", Value = values.DeedStatus, Icon = "fa-file-text-o" });
                    if (!string.IsNullOrEmpty(values.Ada)) values.Features.Add(new PropertyFeature { Title = "Ada No", Value = values.Ada, Icon = "fa-map-o" });
                    if (!string.IsNullOrEmpty(values.Parsel)) values.Features.Add(new PropertyFeature { Title = "Parsel No", Value = values.Parsel, Icon = "fa-map-o" });
                    if (!string.IsNullOrEmpty(values.Emsal)) values.Features.Add(new PropertyFeature { Title = "Emsal (Kaks)", Value = values.Emsal, Icon = "fa-pie-chart" });
                    if (!string.IsNullOrEmpty(values.Gabari)) values.Features.Add(new PropertyFeature { Title = "Gabari", Value = values.Gabari, Icon = "fa-bar-chart" });
                    
                    if (!string.IsNullOrEmpty(values.CommercialType)) values.Features.Add(new PropertyFeature { Title = "İş Yeri Tipi", Value = values.CommercialType, Icon = "fa-briefcase" });
                }
                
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


        public async Task<List<ResultProductListWithCategoryDto>> GetProductAdvertListByEmployeeAsync(int id)
        {
            string query = @"Select p.ProductID, p.Title, p.Price, p.City, p.District, p.CoverImage, p.Description, p.Type, p.Address,
                             c.CategoryName, pd.BedRoomCount, pd.BathCount, pd.ProductSize, pd.RoomCount, p.LivingRoomCount, pd.LandArea,
                             e.Name, e.Title as Gorev, e.ImageUrl as EmployeeImageUrl
                             from Product p
                             inner join Category c on p.CategoryID = c.CategoryID
                             left join ProductDetails pd on p.ProductID = pd.ProductID
                             left join Employee e on p.EmployeeID = e.EmployeeID
                             where p.EmployeeId=@employeeId";
            var parameters = new DynamicParameters();
            parameters.Add("@employeeId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultProductListWithCategoryDto>(query, parameters);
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
            string queryProduct = "Update Product Set Title=@title, Price=@price, City=@city, District=@district, CoverImage=@coverImage, Description=@description, Type=@type, Address=@Address, CategoryID=@CategoryID, EmployeeID=@employeeID, Location=@Location, LivingRoomCount=@livingRoomCount Where ProductID=@productID;";

            string queryDetails = "IF EXISTS (SELECT 1 FROM ProductDetails WHERE ProductID=@productID) " +
                                  "BEGIN " +
                                  "Update ProductDetails Set RoomCount=@roomCount, BathCount=@bathCount, BedRoomCount=@bedRoomCount, GarageSize=@garageSize, BuiltYear=@builtYear, VideoUrl=@videoUrl, ProductSize=@productSize, Heating=@heating, Floor=@floor, TotalFloors=@totalFloors, Balcony=@balcony, Elevator=@elevator, InSite=@inSite, EligibleForCredit=@eligibleForCredit, MasterBathroom=@masterBathroom, DressingRoom=@dressingRoom, UnderfloorHeating=@underfloorHeating, SmartHome=@smartHome, DeedStatus=@deedStatus, StructureStatus=@structureStatus, LandArea=@landArea, Ada=@ada, Parsel=@parsel, Emsal=@emsal, Gabari=@gabari, CommercialType=@commercialType, StructureType=@structureType Where ProductID=@productID; " +
                                  "END " +
                                  "ELSE " +
                                  "BEGIN " +
                                  "Insert Into ProductDetails (ProductID, RoomCount, BathCount, BedRoomCount, GarageSize, BuiltYear, VideoUrl, ProductSize, Heating, Floor, TotalFloors, Balcony, Elevator, InSite, EligibleForCredit, MasterBathroom, DressingRoom, UnderfloorHeating, SmartHome, DeedStatus, StructureStatus, LandArea, Ada, Parsel, Emsal, Gabari, CommercialType, StructureType) " +
                                  "Values (@productID, @roomCount, @bathCount, @bedRoomCount, @garageSize, @builtYear, @videoUrl, @productSize, @heating, @floor, @totalFloors, @balcony, @elevator, @inSite, @eligibleForCredit, @masterBathroom, @dressingRoom, @underfloorHeating, @smartHome, @deedStatus, @structureStatus, @landArea, @ada, @parsel, @emsal, @gabari, @commercialType, @structureType); " +
                                  "END;";

            string queryDeleteImages = "Delete From ProductImage Where ProductID=@productID";
            string queryInsertImage = "Insert Into ProductImage (ImageUrl, ProductID) Values (@imageUrl, @productID)";

            using (var connection = _context.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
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
                        parameters.Add("@employeeID", updateProductDto.EmployeeID > 0 ? updateProductDto.EmployeeID : (object)DBNull.Value);
                        parameters.Add("@Location", updateProductDto.Location);
                        parameters.Add("@productID", updateProductDto.ProductID);
                        parameters.Add("@livingRoomCount", updateProductDto.LivingRoomCount);
                        
                        await connection.ExecuteAsync(queryProduct, parameters, transaction);

                        var detailParams = new DynamicParameters();
                        detailParams.Add("@productID", updateProductDto.ProductID);
                        detailParams.Add("@roomCount", updateProductDto.RoomCount);
                        detailParams.Add("@bathCount", updateProductDto.BathCount);
                        detailParams.Add("@bedRoomCount", updateProductDto.BedRoomCount);
                        detailParams.Add("@productSize", updateProductDto.ProductSize);
                        detailParams.Add("@garageSize", updateProductDto.GarageSize);
                        detailParams.Add("@builtYear", updateProductDto.BuiltYear);
                        detailParams.Add("@videoUrl", updateProductDto.VideoUrl);
                        detailParams.Add("@heating", updateProductDto.Heating);
                        detailParams.Add("@floor", updateProductDto.Floor);
                        detailParams.Add("@totalFloors", updateProductDto.TotalFloors);
                        detailParams.Add("@balcony", updateProductDto.Balcony);
                        detailParams.Add("@elevator", updateProductDto.Elevator);
                        detailParams.Add("@inSite", updateProductDto.InSite);
                        detailParams.Add("@eligibleForCredit", updateProductDto.EligibleForCredit);
                        detailParams.Add("@masterBathroom", updateProductDto.MasterBathroom);
                        detailParams.Add("@dressingRoom", updateProductDto.DressingRoom);
                        detailParams.Add("@underfloorHeating", updateProductDto.UnderfloorHeating);
                        detailParams.Add("@smartHome", updateProductDto.SmartHome);
                        detailParams.Add("@deedStatus", updateProductDto.DeedStatus);
                        detailParams.Add("@structureStatus", updateProductDto.StructureStatus);
                        detailParams.Add("@landArea", updateProductDto.LandArea);
                        detailParams.Add("@ada", updateProductDto.Ada);
                        detailParams.Add("@parsel", updateProductDto.Parsel);
                        detailParams.Add("@emsal", updateProductDto.Emsal);
                        detailParams.Add("@gabari", updateProductDto.Gabari);
                        detailParams.Add("@commercialType", updateProductDto.CommercialType);
                        detailParams.Add("@structureType", updateProductDto.StructureType);

                        await connection.ExecuteAsync(queryDetails, detailParams, transaction);

                        if (updateProductDto.Images != null && updateProductDto.Images.Any())
                        {
                            await connection.ExecuteAsync(queryDeleteImages, new { productID = updateProductDto.ProductID }, transaction);
                            foreach (var imageUrl in updateProductDto.Images)
                            {
                                if(!string.IsNullOrWhiteSpace(imageUrl))
                                {
                                    var imgParams = new DynamicParameters();
                                    imgParams.Add("@imageUrl", imageUrl);
                                    imgParams.Add("@productID", updateProductDto.ProductID);
                                    await connection.ExecuteAsync(queryInsertImage, imgParams, transaction);
                                }
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task<List<ResultProductListWithCategoryDto>> GetAllProductsWithFullDetailsAsync()
        {
            string query = "Select Product.ProductID,Product.Price,City,District,Product.Title,CoverImage,Employee.Title as Gorev,Product.Description,Product.Type,Address,ProductDetails.ProductSize,ProductDetails.LandArea,BedRoomCount,ProductDetails.RoomCount,BathCount,Product.LivingRoomCount,Employee.Name,Category.CategoryName,Employee.ImageUrl as EmployeeImageUrl,Product.CreatedDate,Product.PortfolioNo " +
                           "from Product " +
                           "inner join Category on Product.CategoryID=Category.CategoryID " +
                           "inner join Employee on Product.EmployeeID=Employee.EmployeeID " +
                           "inner join ProductDetails on Product.ProductID=ProductDetails.ProductID;";
            using (var connection = _context.CreateConnection())
            {
                var values = (await connection.QueryAsync<ResultProductListWithCategoryDto>(query)).ToList();
                
                foreach(var item in values)
                {
                        item.Features = new List<PropertyFeature>();
                        
                        if (item.ProductSize.HasValue) item.Features.Add(new PropertyFeature { Title = "Metrekare", Value = item.ProductSize + " m²", Icon = "fa-expand" });
                        
                        if (item.RoomCount.HasValue) {
                            string rVal = item.LivingRoomCount.HasValue ? item.RoomCount.ToString() + "+" + item.LivingRoomCount.ToString() : item.RoomCount.ToString();
                            item.Features.Add(new PropertyFeature { Title = "Oda Sayısı", Value = rVal, Icon = "fa-bed" });
                        }
                        
                        if (item.BathCount.HasValue && item.BathCount > 0) item.Features.Add(new PropertyFeature { Title = "Banyo", Value = item.BathCount.ToString(), Icon = "fa-bath" });
                    }
                
                return values;
            }
        }

        public async Task<List<ResultProductListWithCategoryDto>> GetFilteredProductsAsync(int? categoryId, string? type, string? city, int? minPrice, int? maxPrice, int? roomCount, int? bathCount, int? bedRoomCount, int? minSize, int? maxSize, string? heating, bool? eligibleForCredit, bool? inSite, int? builtYear, bool? masterBathroom = null, bool? dressingRoom = null, bool? underfloorHeating = null, bool? smartHome = null)
        {
            var parameters = new DynamicParameters();
            string whereClause = "WHERE Product.IsApproved = 1 ";
            
            if (categoryId.HasValue && categoryId > 0)
            {
                whereClause += "AND Product.CategoryID = @categoryId ";
                parameters.Add("@categoryId", categoryId);
            }
            if (!string.IsNullOrEmpty(type))
            {
                whereClause += "AND Product.Type = @type ";
                parameters.Add("@type", type);
            }
            if (!string.IsNullOrEmpty(city))
            {
                whereClause += "AND Product.City = @city ";
                parameters.Add("@city", city);
            }
            if (minPrice.HasValue)
            {
                whereClause += "AND Product.Price >= @minPrice ";
                parameters.Add("@minPrice", minPrice);
            }
            if (maxPrice.HasValue)
            {
                whereClause += "AND Product.Price <= @maxPrice ";
                parameters.Add("@maxPrice", maxPrice);
            }
            if (roomCount.HasValue && roomCount > 0)
            {
                whereClause += "AND ProductDetails.RoomCount >= @roomCount ";
                parameters.Add("@roomCount", roomCount);
            }
            if (bathCount.HasValue && bathCount > 0)
            {
                whereClause += "AND ProductDetails.BathCount >= @bathCount ";
                parameters.Add("@bathCount", bathCount);
            }
            if (bedRoomCount.HasValue && bedRoomCount > 0)
            {
                whereClause += "AND ProductDetails.BedRoomCount >= @bedRoomCount ";
                parameters.Add("@bedRoomCount", bedRoomCount);
            }
            if (minSize.HasValue)
            {
                whereClause += "AND ProductDetails.ProductSize >= @minSize ";
                parameters.Add("@minSize", minSize);
            }
            if (maxSize.HasValue)
            {
                whereClause += "AND ProductDetails.ProductSize <= @maxSize ";
                parameters.Add("@maxSize", maxSize);
            }
            if (!string.IsNullOrEmpty(heating))
            {
                whereClause += "AND ProductDetails.Heating = @heating ";
                parameters.Add("@heating", heating);
            }
            if (eligibleForCredit.HasValue && eligibleForCredit.Value)
            {
                whereClause += "AND ProductDetails.EligibleForCredit = 1 ";
            }
            if (inSite.HasValue && inSite.Value)
            {
                whereClause += "AND ProductDetails.InSite = 1 ";
            }
            if (masterBathroom.HasValue && masterBathroom.Value)
            {
                whereClause += "AND ProductDetails.MasterBathroom = 1 ";
            }
            if (dressingRoom.HasValue && dressingRoom.Value)
            {
                whereClause += "AND ProductDetails.DressingRoom = 1 ";
            }
            if (underfloorHeating.HasValue && underfloorHeating.Value)
            {
                whereClause += "AND ProductDetails.UnderfloorHeating = 1 ";
            }
            if (smartHome.HasValue && smartHome.Value)
            {
                whereClause += "AND ProductDetails.SmartHome = 1 ";
            }
            if (builtYear.HasValue)
            {
                whereClause += "AND ProductDetails.BuiltYear >= @builtYear ";
                parameters.Add("@builtYear", builtYear);
            }

            string query = "Select Product.ProductID,Product.Price,City,District,Product.Title,CoverImage,Employee.Title as Gorev,Product.Description,Product.Type,Address,ProductDetails.ProductSize,ProductDetails.LandArea,BedRoomCount,ProductDetails.RoomCount,BathCount,Product.LivingRoomCount,Employee.Name,Category.CategoryName,Employee.ImageUrl as EmployeeImageUrl,Product.CreatedDate,Product.PortfolioNo " +
                           "from Product " +
                           "inner join Category on Product.CategoryID=Category.CategoryID " +
                           "inner join Employee on Product.EmployeeID=Employee.EmployeeID " +
                           "inner join ProductDetails on Product.ProductID=ProductDetails.ProductID " +
                           whereClause + 
                           " ORDER BY Product.ProductID DESC;";

            using (var connection = _context.CreateConnection())
            {
                var values = (await connection.QueryAsync<ResultProductListWithCategoryDto>(query, parameters)).ToList();
                
                foreach(var item in values)
                {
                        item.Features = new List<PropertyFeature>();
                        
                        if (item.ProductSize.HasValue) item.Features.Add(new PropertyFeature { Title = "Metrekare", Value = item.ProductSize + " m²", Icon = "fa-expand" });
                        
                        if (item.RoomCount.HasValue) {
                            string rVal = item.LivingRoomCount.HasValue ? item.RoomCount.ToString() + "+" + item.LivingRoomCount.ToString() : item.RoomCount.ToString();
                            item.Features.Add(new PropertyFeature { Title = "Oda Sayısı", Value = rVal, Icon = "fa-bed" });
                        }
                        
                        if (item.BathCount.HasValue && item.BathCount > 0) item.Features.Add(new PropertyFeature { Title = "Banyo", Value = item.BathCount.ToString(), Icon = "fa-bath" });
                }
                
                return values;
            }
        }
    }
}
