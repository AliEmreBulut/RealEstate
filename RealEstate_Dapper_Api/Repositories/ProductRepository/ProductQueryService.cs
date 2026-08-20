using Dapper;
using RealEstate_Dapper_Api.Dtos;
using RealEstate_Dapper_Api.Dtos.ProductDtos;
using RealEstate_Dapper_Api.Enums;
using RealEstate_Dapper_Api.Models.DapperContext;

namespace RealEstate_Dapper_Api.Repositories.ProductRepository;

public sealed class ProductQueryService : IProductQueryService
{
    private readonly Context _context;

    public ProductQueryService(Context context)
    {
        _context = context;
    }

    public async Task<PagedResult<ResultProductDto>> GetAllProductAsync(
        int pageNumber = 1,
        int pageSize = 10,
        bool approvedOnly = true
    )
    {
        const string query = """
            SELECT COUNT(*) FROM Product WHERE @approvedOnly = 0 OR IsApproved = 1;

            SELECT p.ProductID, p.Title, p.Price, p.City, p.District, p.CoverImage,
                   p.Type, p.Address, p.Description, p.CategoryID, p.CreatedDate,
                   p.IsApproved, p.AppUserId, p.PortfolioNo, c.CategoryName,
                   u.NameSurname AS EmployeeName, u.ImageUrl AS EmployeeImageUrl,
                   pd.RoomCount, pd.LivingRoomCount, pd.BathCount, pd.BedRoomCount,
                   pd.ProductSize
            FROM Product p
            LEFT JOIN Category c ON c.CategoryID = p.CategoryID
            LEFT JOIN AppUser u ON u.UserId = p.AppUserId
            LEFT JOIN ProductDetails pd ON pd.ProductID = p.ProductID
            WHERE @approvedOnly = 0 OR p.IsApproved = 1
            ORDER BY p.ProductID DESC
            OFFSET (@pageNumber - 1) * @pageSize ROWS
            FETCH NEXT @pageSize ROWS ONLY;
            """;

        using var connection = _context.CreateConnection();
        using var multi = await connection.QueryMultipleAsync(
            query,
            new { pageNumber, pageSize, approvedOnly });
        return new PagedResult<ResultProductDto>
        {
            TotalCount = await multi.ReadFirstAsync<int>(),
            Items = (await multi.ReadAsync<ResultProductDto>()).ToList(),
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<PagedResult<ResultProductListWithCategoryDto>> ResultProductWithSearchList(
        string searchKeyValue,
        int propertyCategoryId,
        string city,
        int pageNumber = 1,
        int pageSize = 10
    )
    {
        var parameters = new DynamicParameters();
        var whereClause = "WHERE p.IsApproved = 1 ";

        if (!string.IsNullOrWhiteSpace(searchKeyValue) && searchKeyValue.Trim().Length >= 3)
        {
            whereClause +=
                "AND (p.Title LIKE @search OR p.Description LIKE @search OR p.City LIKE @search "
                + "OR p.District LIKE @search OR p.Address LIKE @search OR p.Type LIKE @search) ";
            parameters.Add("@search", $"%{searchKeyValue.Trim()}%");
        }

        if (propertyCategoryId > 0)
        {
            whereClause += "AND p.CategoryID = @categoryId ";
            parameters.Add("@categoryId", propertyCategoryId);
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            whereClause += "AND p.City = @city ";
            parameters.Add("@city", city.Trim());
        }

        var query = $"""
            SELECT COUNT(*)
            FROM Product p
            LEFT JOIN ProductDetails pd ON pd.ProductID = p.ProductID
            {whereClause};

            SELECT p.ProductID, p.Price, p.City, p.District, p.Title, p.CoverImage,
                   u.Title AS AgentTitle, p.Description, p.Type, p.Address, pd.ProductSize,
                   pd.LandArea, pd.BedRoomCount, pd.RoomCount, pd.LivingRoomCount,
                   pd.BathCount, u.NameSurname AS Name, c.CategoryName,
                   u.ImageUrl AS EmployeeImageUrl, p.CreatedDate, p.PortfolioNo
            FROM Product p
            LEFT JOIN Category c ON c.CategoryID = p.CategoryID
            LEFT JOIN ProductDetails pd ON pd.ProductID = p.ProductID
            LEFT JOIN AppUser u ON u.UserId = p.AppUserId
            {whereClause}
            ORDER BY p.ProductID DESC
            OFFSET (@pageNumber - 1) * @pageSize ROWS
            FETCH NEXT @pageSize ROWS ONLY;
            """;
        parameters.Add("@pageNumber", pageNumber);
        parameters.Add("@pageSize", pageSize);

        using var connection = _context.CreateConnection();
        using var multi = await connection.QueryMultipleAsync(query, parameters);
        var totalCount = await multi.ReadFirstAsync<int>();
        var items = (await multi.ReadAsync<ResultProductListWithCategoryDto>()).ToList();
        MapFeatures(items);

        return new PagedResult<ResultProductListWithCategoryDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<List<string>> GetAllCitiesAsync()
    {
        const string query =
            "SELECT DISTINCT City FROM Product "
            + "WHERE IsApproved = 1 AND City IS NOT NULL AND City <> '' ORDER BY City";
        using var connection = _context.CreateConnection();
        return (await connection.QueryAsync<string>(query)).ToList();
    }

    public async Task<List<ResultProductDto>> GetAllProductWithCategoryAsync()
    {
        const string query = """
            SELECT p.ProductID, p.Title, p.Price, p.City, p.District, p.CoverImage,
                   p.Type, p.Address, p.Description, p.CategoryID, p.CreatedDate,
                   p.IsApproved, p.AppUserId, p.PortfolioNo, c.CategoryName,
                   u.NameSurname AS EmployeeName, u.ImageUrl AS EmployeeImageUrl,
                   pd.RoomCount, pd.LivingRoomCount, pd.BathCount, pd.BedRoomCount,
                   pd.ProductSize
            FROM Product p
            INNER JOIN Category c ON p.CategoryID = c.CategoryID
            LEFT JOIN AppUser u ON u.UserId = p.AppUserId
            LEFT JOIN ProductDetails pd ON pd.ProductID = p.ProductID
            WHERE p.IsApproved = 1
            """;
        using var connection = _context.CreateConnection();
        return (await connection.QueryAsync<ResultProductDto>(query)).ToList();
    }

    public async Task<List<ResultProductDto>> GetLast5ProductAsync()
    {
        const string query = """
            SELECT TOP (5) p.ProductID, p.Title, p.Price, p.City, p.District,
                   p.CoverImage, p.Type, p.Address, p.Description, p.CategoryID,
                   p.CreatedDate, p.IsApproved, p.AppUserId, p.PortfolioNo,
                   pd.RoomCount, pd.LivingRoomCount, pd.BathCount, pd.BedRoomCount,
                   pd.ProductSize
            FROM Product p
            LEFT JOIN ProductDetails pd ON pd.ProductID = p.ProductID
            WHERE p.Type = @type AND p.IsApproved = 1
            ORDER BY p.ProductID DESC;
            """;
        using var connection = _context.CreateConnection();
        return (await connection.QueryAsync<ResultProductDto>(query, new { type = ProductType.Sale })).ToList();
    }

    public async Task<List<ResultProductListWithCategoryDto>> GetProductAdvertListByEmployeeAsync(
        int id,
        bool approvedOnly = true)
    {
        var query = """
            SELECT p.ProductID, p.Title, p.Price, p.City, p.District, p.CoverImage,
                   p.Description, p.Type, p.Address, p.CreatedDate, p.IsApproved, p.AppUserId,
                   c.CategoryName, pd.BedRoomCount,
                   pd.BathCount, pd.ProductSize, pd.RoomCount, pd.LivingRoomCount,
                   u.NameSurname AS Name, u.Title AS AgentTitle, u.ImageUrl AS EmployeeImageUrl
            FROM Product p
            LEFT JOIN Category c ON p.CategoryID = c.CategoryID
            LEFT JOIN ProductDetails pd ON p.ProductID = pd.ProductID
            LEFT JOIN AppUser u ON p.AppUserId = u.UserId
            WHERE p.AppUserId = @id
            """;
        if (approvedOnly)
            query += " AND p.IsApproved = 1";
        query += " ORDER BY p.ProductID DESC";
        using var connection = _context.CreateConnection();
        var items = (await connection.QueryAsync<ResultProductListWithCategoryDto>(query, new { id })).ToList();
        MapFeatures(items);
        return items;
    }

    public async Task<List<ResultProductListWithCategoryDto>> GetAllProductsWithFullDetailsAsync()
    {
        const string query = """
            SELECT p.ProductID, p.Price, p.City, p.District, p.Title, p.CoverImage,
                   u.Title AS AgentTitle, p.Description, p.Type, p.Address, pd.ProductSize,
                   pd.LandArea, pd.BedRoomCount, pd.RoomCount, pd.LivingRoomCount,
                   pd.BathCount, u.NameSurname AS Name, c.CategoryName,
                   u.ImageUrl AS EmployeeImageUrl, p.CreatedDate, p.PortfolioNo
            FROM Product p
            LEFT JOIN Category c ON p.CategoryID = c.CategoryID
            LEFT JOIN AppUser u ON u.UserId = p.AppUserId
            LEFT JOIN ProductDetails pd ON p.ProductID = pd.ProductID
            WHERE p.IsApproved = 1
            """;
        using var connection = _context.CreateConnection();
        var items = (await connection.QueryAsync<ResultProductListWithCategoryDto>(query)).ToList();
        MapFeatures(items);
        return items;
    }

    public async Task<List<ResultProductListWithCategoryDto>> GetFilteredProductsAsync(
        int? categoryId,
        string? type,
        string? city,
        int? minPrice,
        int? maxPrice,
        int? roomCount,
        int? bathCount,
        int? bedRoomCount,
        int? minSize,
        int? maxSize,
        string? heating,
        bool? eligibleForCredit,
        bool? inSite,
        int? builtYear,
        bool? masterBathroom = null,
        bool? dressingRoom = null,
        bool? underfloorHeating = null,
        bool? smartHome = null
    )
    {
        var parameters = new DynamicParameters();
        var whereClause = "WHERE p.IsApproved = 1 ";

        AddValueFilter(categoryId is > 0, "p.CategoryID = @categoryId", "categoryId", categoryId);
        AddValueFilter(!string.IsNullOrWhiteSpace(type), "p.Type = @type", "type", type?.Trim());
        AddValueFilter(!string.IsNullOrWhiteSpace(city), "p.City = @city", "city", city?.Trim());
        AddValueFilter(minPrice.HasValue, "p.Price >= @minPrice", "minPrice", minPrice);
        AddValueFilter(maxPrice.HasValue, "p.Price <= @maxPrice", "maxPrice", maxPrice);
        AddValueFilter(roomCount is > 0, "pd.RoomCount >= @roomCount", "roomCount", roomCount);
        AddValueFilter(bathCount is > 0, "pd.BathCount >= @bathCount", "bathCount", bathCount);
        AddValueFilter(bedRoomCount is > 0, "pd.BedRoomCount >= @bedRoomCount", "bedRoomCount", bedRoomCount);
        AddValueFilter(minSize.HasValue, "pd.ProductSize >= @minSize", "minSize", minSize);
        AddValueFilter(maxSize.HasValue, "pd.ProductSize <= @maxSize", "maxSize", maxSize);
        AddValueFilter(!string.IsNullOrWhiteSpace(heating), "pd.Heating = @heating", "heating", heating?.Trim());
        AddFlagFilter(eligibleForCredit == true, "pd.EligibleForCredit = 1");
        AddFlagFilter(inSite == true, "pd.InSite = 1");
        AddFlagFilter(masterBathroom == true, "pd.MasterBathroom = 1");
        AddFlagFilter(dressingRoom == true, "pd.DressingRoom = 1");
        AddFlagFilter(underfloorHeating == true, "pd.UnderfloorHeating = 1");
        AddFlagFilter(smartHome == true, "pd.SmartHome = 1");
        AddValueFilter(builtYear.HasValue, "pd.BuiltYear >= @builtYear", "builtYear", builtYear);

        var query = $"""
            SELECT p.ProductID, p.Price, p.City, p.District, p.Title, p.CoverImage,
                   u.Title AS AgentTitle, p.Description, p.Type, p.Address, pd.ProductSize,
                   pd.LandArea, pd.BedRoomCount, pd.RoomCount, pd.LivingRoomCount,
                   pd.BathCount, u.NameSurname AS Name, c.CategoryName,
                   u.ImageUrl AS EmployeeImageUrl, p.CreatedDate, p.PortfolioNo
            FROM Product p
            LEFT JOIN Category c ON p.CategoryID = c.CategoryID
            LEFT JOIN AppUser u ON u.UserId = p.AppUserId
            LEFT JOIN ProductDetails pd ON p.ProductID = pd.ProductID
            {whereClause}
            ORDER BY p.ProductID DESC;
            """;

        using var connection = _context.CreateConnection();
        var items = (await connection.QueryAsync<ResultProductListWithCategoryDto>(query, parameters)).ToList();
        MapFeatures(items);
        return items;

        void AddValueFilter(bool condition, string sql, string parameterName, object? value)
        {
            if (!condition)
                return;

            whereClause += $"AND {sql} ";
            parameters.Add(parameterName, value);
        }

        void AddFlagFilter(bool condition, string sql)
        {
            if (condition)
                whereClause += $"AND {sql} ";
        }
    }

    private static void MapFeatures(IEnumerable<ResultProductListWithCategoryDto> items)
    {
        foreach (var item in items)
            ProductFeatureMapper.MapFeatures(item);
    }
}
