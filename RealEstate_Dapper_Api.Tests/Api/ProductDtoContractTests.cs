using System.Reflection;
using RealEstate_Dapper_Api.Repositories.ProductRepository;

namespace RealEstate_Dapper_Api.Tests.Api;

// Urun yanitlari API tarafinda uretilir; UI ayni sozlesmeyi kullanmazsa alanlar sessizce bos
// kalir. Bu testler o kaymayi derleme sonrasi yakalar. Faz 4'ten sonra yalnizca uc rol vardir:
// liste (ResultProductDto), kart (ResultProductListWithCategoryDto), detay (GetByIdProductDto).
public sealed class ProductDtoContractTests
{
    [Fact]
    public void CardDto_HasIdenticalShapeOnApiAndUi()
    {
        var apiShape = Shape(typeof(RealEstate_Dapper_Api.Dtos.ProductDtos.ResultProductListWithCategoryDto));
        var uiShape = Shape(typeof(RealEstate_Dapper_UI.Dtos.ProductDtos.ResultProductListWithCategoryDto));

        Assert.Equal(apiShape, uiShape);
    }

    [Fact]
    public void ListDto_HasIdenticalShapeOnApiAndUi()
    {
        var apiShape = Shape(typeof(RealEstate_Dapper_Api.Dtos.ProductDtos.ResultProductDto));
        var uiShape = Shape(typeof(RealEstate_Dapper_UI.Dtos.ProductDtos.ResultProductDto));

        Assert.Equal(apiShape, uiShape);
    }

    [Fact]
    public void DetailDto_HasIdenticalShapeOnApiAndUi()
    {
        var apiShape = Shape(typeof(RealEstate_Dapper_Api.Dtos.ProductDtos.GetByIdProductDto));
        var uiShape = Shape(typeof(RealEstate_Dapper_UI.Dtos.ProductDtos.ResultProductSingleDto));

        Assert.Equal(apiShape, uiShape);
    }

    [Fact]
    public void MineEndpoint_ProducesCardDto()
    {
        var method = typeof(IProductQueryService)
            .GetMethod(nameof(IProductQueryService.GetProductAdvertListByEmployeeAsync))!;

        Assert.Equal(
            typeof(Task<List<RealEstate_Dapper_Api.Dtos.ProductDtos.ResultProductListWithCategoryDto>>),
            method.ReturnType);
    }

    [Fact]
    public void CardDto_ExposesAgentTitleInsteadOfGorev()
    {
        foreach (var type in new[]
                 {
                     typeof(RealEstate_Dapper_Api.Dtos.ProductDtos.ResultProductListWithCategoryDto),
                     typeof(RealEstate_Dapper_UI.Dtos.ProductDtos.ResultProductListWithCategoryDto)
                 })
        {
            Assert.NotNull(type.GetProperty("AgentTitle"));
            Assert.Null(type.GetProperty("Gorev"));
        }
    }

    [Theory]
    [InlineData("ResultProductAdvertListWithCategoryByEmployeeDto")]
    [InlineData("ResultProductWithCategoryDto")]
    public void RetiredProductDto_IsNotReintroduced(string retiredTypeName)
    {
        var assemblies = new[]
        {
            typeof(RealEstate_Dapper_Api.Dtos.ProductDtos.ResultProductListWithCategoryDto).Assembly,
            typeof(RealEstate_Dapper_UI.Dtos.ProductDtos.ResultProductListWithCategoryDto).Assembly
        };

        var reintroduced = assemblies
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.Name == retiredTypeName)
            .Select(type => type.FullName!)
            .ToArray();

        Assert.Empty(reintroduced);
    }

    [Fact]
    public void ProductResultDtos_AreLimitedToThreeRoles()
    {
        var resultDtoNames = typeof(RealEstate_Dapper_Api.Dtos.ProductDtos.ProductDetailsResultDto).Assembly
            .GetTypes()
            .Where(type => type.Namespace == "RealEstate_Dapper_Api.Dtos.ProductDtos")
            .Where(type => type.IsClass && !type.IsAbstract)
            .Where(type => typeof(RealEstate_Dapper_Api.Dtos.ProductDtos.ProductDetailsResultDto)
                .IsAssignableFrom(type) && type != typeof(RealEstate_Dapper_Api.Dtos.ProductDtos.ProductDetailsResultDto))
            .Select(type => type.Name)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(
            new[] { "GetByIdProductDto", "ResultProductDto", "ResultProductListWithCategoryDto" },
            resultDtoNames);
    }

    private static string[] Shape(Type type) => type
        .GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .Select(property => $"{property.Name}:{TypeName(property.PropertyType)}")
        .OrderBy(value => value, StringComparer.Ordinal)
        .ToArray();

    // Iki DTO farkli assembly'lerde yasadigi icin tip kimligi degil, ad bazli sekil karsilastirilir.
    private static string TypeName(Type type) => type.IsGenericType
        ? $"{type.Name}<{string.Join(",", type.GetGenericArguments().Select(TypeName))}>"
        : type.Name;
}
