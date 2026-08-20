namespace RealEstate_Dapper_Api.Enums;

// Product.Type icin tek kanonik deger kumesi. Veritabani Turkish_CI_AS (aksana duyarli)
// kullandigi icin "Satilik" ile "Satılık" farkli degerlerdir; sorgular ve seed verisi
// yalnizca buradaki sabitleri kullanmalidir.
public static class ProductType
{
    public const string Sale = "Satılık";
    public const string Rent = "Kiralık";
}
