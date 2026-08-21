using System.Globalization;
using RealEstate_Dapper_UI.Dtos.ProductDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_Api.Tests.Ui;

public sealed class PropertyFeatureBuilderTests
{
    private readonly PropertyFeatureBuilder _builder = new();

    [Fact]
    public void Build_AlwaysAddsPropertyTypeAndPublishDate()
    {
        var product = new ResultProductSingleDto
        {
            CategoryName = "Daire",
            Type = "Satılık",
            CreatedDate = DateTime.Now
        };

        var features = _builder.Build(product);

        Assert.Equal("Daire / Satılık", ValueOf(features, "Emlak Tipi"));
        Assert.Equal("Bugün yayına girdi", ValueOf(features, "Yayınlanma Tarihi"));
    }

    [Fact]
    public void Build_SkipsUnsetOptionalFields()
    {
        var product = new ResultProductSingleDto
        {
            CategoryName = "Daire",
            Type = "Kiralık",
            CreatedDate = DateTime.Now
        };

        var features = _builder.Build(product);
        var titles = features.Select(x => x.Title).ToList();

        Assert.DoesNotContain("Portföy No", titles);
        Assert.DoesNotContain("m² (Net)", titles);
        Assert.DoesNotContain("Banyo Sayısı", titles);
        Assert.DoesNotContain("Krediye Uygun", titles);
    }

    [Fact]
    public void Build_ForResidentialCategory_AddsResidentialFeaturesOnly()
    {
        var product = new ResultProductSingleDto
        {
            CategoryName = "Daire",
            Type = "Satılık",
            CreatedDate = DateTime.Now.AddDays(-3),
            PortfolioNo = "P-100",
            ProductSize = 120,
            RoomCount = 3,
            LivingRoomCount = 1,
            BathCount = 2,
            Balcony = true,
            Elevator = false,
            EligibleForCredit = true,
            GarageSize = "2 Araçlık",
            LandArea = 500,
            CommercialType = "Ofis"
        };

        var features = _builder.Build(product);

        Assert.Equal("P-100", ValueOf(features, "Portföy No"));
        Assert.Equal("120", ValueOf(features, "m² (Net)"));
        Assert.Equal("3+1", ValueOf(features, "Oda Sayısı"));
        Assert.Equal("Var", ValueOf(features, "Balkon"));
        Assert.Equal("Yok", ValueOf(features, "Asansör"));
        Assert.Equal("Evet", ValueOf(features, "Krediye Uygun"));
        Assert.Equal("3 gündür yayında", ValueOf(features, "Yayınlanma Tarihi"));

        var titles = features.Select(x => x.Title).ToList();
        Assert.DoesNotContain("Garaj", titles);
        Assert.DoesNotContain("Arsa (m²)", titles);
        Assert.DoesNotContain("İş Yeri Tipi", titles);
    }

    [Fact]
    public void Build_ForVillaCategory_AddsGarage()
    {
        var product = new ResultProductSingleDto
        {
            CategoryName = "Villa",
            Type = "Satılık",
            CreatedDate = DateTime.Now,
            GarageSize = "2 Araçlık"
        };

        var features = _builder.Build(product);

        Assert.Equal("2 Araçlık", ValueOf(features, "Garaj"));
    }

    [Fact]
    public void Build_ForLandCategory_AddsLandFeaturesOnly()
    {
        var product = new ResultProductSingleDto
        {
            CategoryName = "Arsa",
            Type = "Satılık",
            CreatedDate = DateTime.Now,
            LandArea = 500,
            Ada = "12",
            Parsel = "34",
            RoomCount = 3
        };

        var features = _builder.Build(product);

        Assert.Equal("500", ValueOf(features, "Arsa (m²)"));
        Assert.Equal("12", ValueOf(features, "Ada"));
        Assert.Equal("34", ValueOf(features, "Parsel"));
        Assert.DoesNotContain("Oda Sayısı", features.Select(x => x.Title));
    }

    [Fact]
    public void Build_ForCommercialCategory_AddsCommercialFeaturesOnly()
    {
        var product = new ResultProductSingleDto
        {
            CategoryName = "\u0130\u015f Yeri",
            Type = "Kiral\u0131k",
            CreatedDate = DateTime.Now,
            CommercialType = "Ofis",
            RoomCount = 4,
            Heating = "Merkezi",
            LandArea = 500
        };

        var features = _builder.Build(product);

        Assert.Equal("Ofis", ValueOf(features, "\u0130\u015f Yeri Tipi"));
        Assert.Equal("4", ValueOf(features, "B\u00f6l\u00fcm Say\u0131s\u0131"));
        Assert.Equal("Merkezi", ValueOf(features, "Is\u0131tma"));
        Assert.DoesNotContain("Arsa (m\u00b2)", features.Select(x => x.Title));
    }

    [Fact]
    public void Build_ForCommercialCategory_MatchesAsciiCategoryName()
    {
        var product = new ResultProductSingleDto
        {
            CategoryName = "Is Yeri",
            Type = "Kiralik",
            CreatedDate = DateTime.Now,
            CommercialType = "Ofis",
            RoomCount = 2,
            Heating = "Merkezi"
        };

        var features = _builder.Build(product);

        Assert.Equal("Ofis", ValueOf(features, "\u0130\u015f Yeri Tipi"));
        Assert.Equal("2", ValueOf(features, "B\u00f6l\u00fcm Say\u0131s\u0131"));
    }

    [Fact]
    public void Build_ForCommercialCategory_WorksUnderInvariantHostCulture()
    {
        var previousCulture = CultureInfo.CurrentCulture;
        var previousUiCulture = CultureInfo.CurrentUICulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");

            var product = new ResultProductSingleDto
            {
                CategoryName = "\u0130\u015f Yeri",
                Type = "Kiral\u0131k",
                CreatedDate = DateTime.Now,
                CommercialType = "Ofis",
                RoomCount = 4,
                Heating = "Merkezi"
            };

            var features = _builder.Build(product);

            Assert.Equal("Ofis", ValueOf(features, "\u0130\u015f Yeri Tipi"));
            Assert.Equal("4", ValueOf(features, "B\u00f6l\u00fcm Say\u0131s\u0131"));
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
            CultureInfo.CurrentUICulture = previousUiCulture;
        }
    }

    [Fact]
    public void Build_ForUnknownCategory_AddsCommonFeaturesOnly()
    {
        var product = new ResultProductSingleDto
        {
            CategoryName = "Devremülk",
            Type = "Satılık",
            CreatedDate = DateTime.Now,
            RoomCount = 3,
            LandArea = 500
        };

        var features = _builder.Build(product);

        Assert.Equal(new[] { "Emlak Tipi", "Yayınlanma Tarihi" }, features.Select(x => x.Title));
    }

    private static string ValueOf(IEnumerable<PropertyFeature> features, string title) =>
        features.Single(x => x.Title == title).Value;
}
