using RealEstate_Dapper_Api.Dtos.ProductDtos;

namespace RealEstate_Dapper_Api.Repositories.ProductRepository;

public static class ProductFeatureMapper
{
    public static void MapFeatures(IHasProductFeatures item)
    {
        item.Features = [];

        Add(item.Features, item.ProductSize, "Metrekare", " m²", "fa-expand");

        if (item.RoomCount.HasValue || item.LivingRoomCount.HasValue)
        {
            var value = $"{item.RoomCount ?? 0}+{item.LivingRoomCount ?? 0}";
            Add(item.Features, value, "Oda Sayısı", icon: "fa-bed");
        }

        if (item.BathCount is > 0)
            Add(item.Features, item.BathCount, "Banyo Sayısı", icon: "fa-bath");
    }

    public static void MapFeatures(GetByIdProductDto item)
    {
        MapFeatures((IHasProductFeatures)item);

        Add(item.Features, item.LandArea, "Arsa Alanı", " m²", "fa-tree");
        Add(item.Features, item.Floor, "Bulunduğu Kat", icon: "fa-building");
        Add(item.Features, item.TotalFloors, "Kat Sayısı", icon: "fa-building-o");
        Add(item.Features, item.Heating, "Isıtma", icon: "fa-fire");
        AddFlag(item.Features, item.Balcony, "Balkon", "Var", "fa-columns");
        AddFlag(item.Features, item.Elevator, "Asansör", "Var", "fa-chevron-circle-up");
        AddFlag(item.Features, item.InSite, "Site İçerisinde", "Evet", "fa-sitemap");
        AddFlag(item.Features, item.MasterBathroom, "Ebeveyn Banyosu", "Var", "fa-bath");
        AddFlag(item.Features, item.DressingRoom, "Giyinme Odası", "Var", "fa-tag");
        AddFlag(item.Features, item.UnderfloorHeating, "Yerden Isıtma", "Var", "fa-fire");
        AddFlag(item.Features, item.SmartHome, "Akıllı Ev Sistemi", "Var", "fa-mobile");
        Add(item.Features, item.GarageSize, "Garaj", icon: "fa-car");
        Add(item.Features, item.BuiltYear, "Yapım Yılı", icon: "fa-calendar");
        Add(item.Features, item.StructureStatus, "Yapı Durumu", icon: "fa-check-circle");
        AddFlag(item.Features, item.EligibleForCredit, "Krediye Uygun", "Evet", "fa-credit-card");
        Add(item.Features, item.DeedStatus, "Tapu Durumu", icon: "fa-file-text-o");
        Add(item.Features, item.Ada, "Ada No", icon: "fa-map-o");
        Add(item.Features, item.Parsel, "Parsel No", icon: "fa-map-o");
        Add(item.Features, item.Emsal, "Emsal (Kaks)", icon: "fa-pie-chart");
        Add(item.Features, item.Gabari, "Gabari", icon: "fa-bar-chart");
        Add(item.Features, item.CommercialType, "İş Yeri Tipi", icon: "fa-briefcase");
    }

    private static void Add(
        ICollection<PropertyFeature> features,
        object? value,
        string title,
        string suffix = "",
        string icon = ""
    )
    {
        var text = value?.ToString();
        if (string.IsNullOrWhiteSpace(text))
            return;

        features.Add(new PropertyFeature { Title = title, Value = text + suffix, Icon = icon });
    }

    private static void AddFlag(
        ICollection<PropertyFeature> features,
        bool? enabled,
        string title,
        string value,
        string icon
    )
    {
        if (enabled == true)
            features.Add(new PropertyFeature { Title = title, Value = value, Icon = icon });
    }
}
