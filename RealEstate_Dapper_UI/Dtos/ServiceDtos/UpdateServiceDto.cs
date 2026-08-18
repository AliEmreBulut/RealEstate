namespace RealEstate_Dapper_UI.Dtos.ServiceDtos
{
    public class UpdateServiceDto
    {

        public int ServiceID { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public bool ServiceStatus { get; set; }
    }
}
