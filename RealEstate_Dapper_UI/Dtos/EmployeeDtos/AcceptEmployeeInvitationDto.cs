using System.ComponentModel.DataAnnotations;

namespace RealEstate_Dapper_UI.Dtos.EmployeeDtos;

public sealed class AcceptEmployeeInvitationDto
{
    [Required]
    public string Token { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [MinLength(12, ErrorMessage = "Şifre en az 12 karakter olmalıdır.")]
    [MaxLength(72, ErrorMessage = "Şifre en fazla 72 karakter olabilir.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
    [Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
