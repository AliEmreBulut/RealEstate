namespace RealEstate_Dapper_UI.Dtos.PopularLocationDtos
{
    public class ResultPopularLocationDto
    {
        public int LocationID { get; set; }
        public string CityName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int ProductCount { get; set; }

    }
}
