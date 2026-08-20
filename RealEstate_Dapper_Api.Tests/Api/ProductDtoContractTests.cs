using System.Reflection;
using RealEstate_Dapper_Api.Repositories.ProductRepository;

namespace RealEstate_Dapper_Api.Tests.Api;

// Products/Mine yaniti API tarafinda ResultProductListWithCategoryDto olarak uretilir; UI ayni
// sozlesmeyi kullanmazsa alanlar sessizce bos kalir. Bu testler o kaymayi derleme sonrasi yakalar.
public sealed class ProductDtoContractTests
{
    [Fact]
    public void MineEndpointDto_HasIdenticalShapeOnApiAndUi()
    {
        var apiShape = Shape(typeof(RealEstate_Dapper_Api.Dtos.ProductDtos.ResultProductListWithCategoryDto));
        var uiShape = Shape(typeof(RealEstate_Dapper_UI.Dtos.ProductDtos.ResultProductListWithCategoryDto));

        Assert.Equal(apiShape, uiShape);
    }

    [Fact]
    public void MineEndpoint_ProducesResultProductListWithCategoryDto()
    {
        var method = typeof(IProductQueryService)
            .GetMethod(nameof(IProductQueryService.GetProductAdvertListByEmployeeAsync))!;

        Assert.Equal(
            typeof(Task<List<RealEstate_Dapper_Api.Dtos.ProductDtos.ResultProductListWithCategoryDto>>),
            method.ReturnType);
    }

    [Fact]
    public void RetiredEmployeeAdvertDto_IsNotReintroduced()
    {
        var assemblies = new[]
        {
            typeof(RealEstate_Dapper_Api.Dtos.ProductDtos.ResultProductListWithCategoryDto).Assembly,
            typeof(RealEstate_Dapper_UI.Dtos.ProductDtos.ResultProductListWithCategoryDto).Assembly
        };

        var reintroduced = assemblies
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.Name == "ResultProductAdvertListWithCategoryByEmployeeDto")
            .Select(type => type.FullName!)
            .ToArray();

        Assert.Empty(reintroduced);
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
