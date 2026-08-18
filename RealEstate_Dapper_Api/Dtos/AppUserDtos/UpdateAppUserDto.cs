namespace RealEstate_Dapper_Api.Dtos.AppUserDtos
{
    public class UpdateAppUserDto
    {
        public int UserId { get; set; }
        public string NameSurname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Password { get; set; }
    }
}
