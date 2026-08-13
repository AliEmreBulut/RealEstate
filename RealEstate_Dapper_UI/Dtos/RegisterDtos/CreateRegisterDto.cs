namespace RealEstate_Dapper_UI.Dtos.RegisterDtos
{
    public class CreateRegisterDto
    {
        public string Name { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public bool IsKvkkAccepted { get; set; }
    }
}
