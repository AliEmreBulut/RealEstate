namespace RealEstate_Dapper_Api.Dtos.WhoWeAreDtos
{
    public class ResultWhoWeAreDetailDto
    {
        public  int WhoWeAreDetailId { get; set; }
        public string Title {  get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string Description1 { get; set; } = string.Empty;
        public string Description2 { get; set; } = string.Empty;


    }
}
