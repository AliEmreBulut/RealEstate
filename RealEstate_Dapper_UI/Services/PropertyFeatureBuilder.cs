using System.Globalization;
using System.Text;
using RealEstate_Dapper_UI.Dtos.ProductDtos;

namespace RealEstate_Dapper_UI.Services
{
    public class PropertyFeatureBuilder : IPropertyFeatureBuilder
    {
        private static readonly CultureInfo TurkishCulture = CultureInfo.GetCultureInfo("tr-TR");
        private static readonly string[] ResidentialKeywords = { "daire", "konut", "villa", "mustakil" };
        private static readonly string[] LandKeywords = { "arsa" };
        private static readonly string[] CommercialKeywords = { "isyeri", "ticari" };

        public List<PropertyFeature> Build(ResultProductSingleDto product)
        {
            ArgumentNullException.ThrowIfNull(product);

            var features = new List<PropertyFeature>();
            AddCommonFeatures(features, product);

            var category = NormalizeForMatch(product.CategoryName);

            if (Matches(category, ResidentialKeywords))
            {
                AddResidentialFeatures(features, product, category);
            }
            else if (Matches(category, LandKeywords))
            {
                AddLandFeatures(features, product);
            }
            else if (Matches(category, CommercialKeywords))
            {
                AddCommercialFeatures(features, product);
            }

            return features;
        }

        private static bool Matches(string normalizedCategory, string[] keywords) =>
            keywords.Any(normalizedCategory.Contains);

        private static string NormalizeForMatch(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            var builder = new StringBuilder(value.Length);
            foreach (var ch in value.Normalize(NormalizationForm.FormC))
            {
                var lower = char.ToLower(ch, TurkishCulture);
                switch (lower)
                {
                    case 'ı':
                    case 'i':
                        builder.Append('i');
                        break;
                    case 'ş':
                        builder.Append('s');
                        break;
                    case 'ğ':
                        builder.Append('g');
                        break;
                    case 'ü':
                        builder.Append('u');
                        break;
                    case 'ö':
                        builder.Append('o');
                        break;
                    case 'ç':
                        builder.Append('c');
                        break;
                    case ' ':
                    case '-':
                    case '_':
                        break;
                    default:
                        builder.Append(lower);
                        break;
                }
            }

            return builder.ToString();
        }

        private static void AddCommonFeatures(List<PropertyFeature> features, ResultProductSingleDto product)
        {
            AddText(features, "Portföy No", product.PortfolioNo, "fa-hashtag");

            Add(features, "Emlak Tipi", product.CategoryName + " / " + product.Type, "fa-home");

            var daysOnline = (DateTime.Now - product.CreatedDate).Days;
            Add(features, "Yayınlanma Tarihi",
                daysOnline == 0 ? "Bugün yayına girdi" : daysOnline + " gündür yayında", "fa-calendar");

            AddNumber(features, "m² (Net)", product.ProductSize, "fa-expand");
            AddNumber(features, "Bina Yapım Yılı", product.BuiltYear, "fa-building-o");
            AddText(features, "Yapının Durumu", product.StructureStatus, "fa-check-square-o");
            AddText(features, "Tapu Durumu", product.DeedStatus, "fa-file-text-o");
            AddFlag(features, "Krediye Uygun", product.EligibleForCredit, "fa-credit-card", "Evet", "Hayır");
        }

        private static void AddResidentialFeatures(List<PropertyFeature> features, ResultProductSingleDto product, string category)
        {
            Add(features, "Oda Sayısı", (product.RoomCount ?? 0) + "+" + (product.LivingRoomCount ?? 0), "fa-bed");

            AddNumber(features, "Banyo Sayısı", product.BathCount, "fa-bath");
            AddText(features, "Bulunduğu Kat", product.Floor, "fa-level-up");
            AddNumber(features, "Kat Sayısı", product.TotalFloors, "fa-building");
            AddText(features, "Isıtma", product.Heating, "fa-fire");
            AddFlag(features, "Balkon", product.Balcony, "fa-sun-o");
            AddFlag(features, "Asansör", product.Elevator, "fa-arrow-up");
            AddFlag(features, "Site İçerisinde", product.InSite, "fa-shield", "Evet", "Hayır");
            AddFlag(features, "Ebeveyn Banyosu", product.MasterBathroom, "fa-bath");
            AddFlag(features, "Giyinme Odası", product.DressingRoom, "fa-tag");
            AddFlag(features, "Yerden Isıtma", product.UnderfloorHeating, "fa-fire");
            AddFlag(features, "Akıllı Ev Sistemi", product.SmartHome, "fa-mobile");

            if (category.Contains("villa"))
            {
                AddText(features, "Garaj", product.GarageSize, "fa-car");
            }
        }

        private static void AddLandFeatures(List<PropertyFeature> features, ResultProductSingleDto product)
        {
            AddNumber(features, "Arsa (m²)", product.LandArea, "fa-map-o");
            AddText(features, "Ada", product.Ada, "fa-map-marker");
            AddText(features, "Parsel", product.Parsel, "fa-map-pin");
            AddText(features, "Emsal (Kaks)", product.Emsal, "fa-pie-chart");
            AddText(features, "Gabari", product.Gabari, "fa-arrows-v");
        }

        private static void AddCommercialFeatures(List<PropertyFeature> features, ResultProductSingleDto product)
        {
            AddText(features, "İş Yeri Tipi", product.CommercialType, "fa-briefcase");
            AddNumber(features, "Bölüm Sayısı", product.RoomCount, "fa-th-large");
            AddText(features, "Isıtma", product.Heating, "fa-fire");
        }

        private static void Add(List<PropertyFeature> features, string title, string value, string icon) =>
            features.Add(new PropertyFeature { Title = title, Value = value, Icon = icon });

        private static void AddText(List<PropertyFeature> features, string title, string? value, string icon)
        {
            if (!string.IsNullOrEmpty(value)) Add(features, title, value, icon);
        }

        private static void AddNumber(List<PropertyFeature> features, string title, int? value, string icon)
        {
            if (value.HasValue) Add(features, title, value.Value.ToString(), icon);
        }

        private static void AddFlag(List<PropertyFeature> features, string title, bool? value, string icon,
            string trueText = "Var", string falseText = "Yok")
        {
            if (value.HasValue) Add(features, title, value.Value ? trueText : falseText, icon);
        }
    }
}
