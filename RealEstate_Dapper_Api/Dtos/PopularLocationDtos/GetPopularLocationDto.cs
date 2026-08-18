namespace RealEstate_Dapper_Api.Dtos.PopularLocationDtos
{
    public class GetPopularLocationDto
    {
        public int LocationID { get; set; }
        public string CityName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
