namespace RealEstate_Dapper_UI.Models
{
    public class PaginationViewModel
    {
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public string UrlTemplate { get; set; } = string.Empty;
    }
}
