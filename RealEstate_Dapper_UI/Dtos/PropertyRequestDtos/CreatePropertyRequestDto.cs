using System.ComponentModel.DataAnnotations;

namespace RealEstate_Dapper_UI.Dtos.PropertyRequestDtos;

public class CreatePropertyRequestDto
{
    public Guid SubmissionKey { get; set; }

    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ad soyad 2-100 karakter arasında olmalıdır.")]
    public string NameSurname { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta adresi zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon numarası zorunludur.")]
    [RegularExpression(@"^\+?[0-9\s()-]{10,20}$", ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "İlan başlığı zorunludur.")]
    [StringLength(150, MinimumLength = 5, ErrorMessage = "İlan başlığı 5-150 karakter arasında olmalıdır.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "İlan açıklaması zorunludur.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "İlan açıklaması 10-2000 karakter arasında olmalıdır.")]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat sıfırdan büyük olmalıdır.")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "Şehir zorunludur.")]
    [StringLength(100, ErrorMessage = "Şehir en fazla 100 karakter olabilir.")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "İlçe zorunludur.")]
    [StringLength(100, ErrorMessage = "İlçe en fazla 100 karakter olabilir.")]
    public string District { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Kategori seçiniz.")]
    public int CategoryID { get; set; }

    public int? AppUserId { get; set; }
}
