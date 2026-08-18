namespace RealEstate_Dapper_Api.Tools
{
    public class GetCheckAppUserViewModel
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;    
        public string Role { get; set; } = string.Empty;
        public bool IsExist {  get; set; }
        public int AuthVersion { get; set; }
    }
}
