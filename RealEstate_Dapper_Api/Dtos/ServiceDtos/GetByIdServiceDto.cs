namespace RealEstate_Dapper_Api.Dtos.ServiceDtos
{
    public class GetByIdServiceDto
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public bool ServiceStatus { get; set; }
    }
}
