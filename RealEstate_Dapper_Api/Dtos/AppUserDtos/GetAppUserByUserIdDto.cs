namespace RealEstate_Dapper_Api.Dtos.AppUserDtos
{
    public class GetAppUserByUserIdDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public byte RoleType { get; set; }
        public string NameSurname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
