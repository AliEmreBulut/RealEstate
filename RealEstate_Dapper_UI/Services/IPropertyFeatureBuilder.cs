using RealEstate_Dapper_UI.Dtos.ProductDtos;

namespace RealEstate_Dapper_UI.Services
{
    /// <summary>
    /// İlan detay sayfasında gösterilecek özellik listesini üretir.
    /// Ortak özellikler her ilan için, geri kalanlar kategoriye göre eklenir.
    /// </summary>
    public interface IPropertyFeatureBuilder
    {
        List<PropertyFeature> Build(ResultProductSingleDto product);
    }
}
