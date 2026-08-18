using FluentValidation;
using RealEstate_Dapper_Api.Dtos.RegisterDtos;

namespace RealEstate_Dapper_Api.Validators;

public sealed class CreateRegisterValidator : AbstractValidator<CreateRegisterDto>
{
    public CreateRegisterValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ad soyad zorunludur.")
            .Length(2, 100).WithMessage("Ad soyad 2-100 karakter arasında olmalıdır.");

        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Kullanıcı adı zorunludur.")
            .Length(3, 100).WithMessage("Kullanıcı adı 3-100 karakter arasında olmalıdır.")
            .Matches(@"^[\p{L}\p{N}._@-]+$")
            .WithMessage("Kullanıcı adı yalnızca harf, rakam, nokta, alt çizgi, @ ve tire içerebilir.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-posta adresi zorunludur.")
            .MaximumLength(100).WithMessage("E-posta adresi en fazla 100 karakter olabilir.")
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Telefon numarası zorunludur.")
            .MaximumLength(20).WithMessage("Telefon numarası en fazla 20 karakter olabilir.")
            .Matches(@"^\+?[0-9\s()-]{10,20}$").WithMessage("Geçerli bir telefon numarası giriniz.");

        RuleFor(x => x.Password)
            .ApplyStrongPasswordPolicy()
            .Must((dto, password) =>
                string.IsNullOrEmpty(password)
                || ((string.IsNullOrWhiteSpace(dto.Username)
                 || !password.Contains(dto.Username, StringComparison.OrdinalIgnoreCase))
                && (string.IsNullOrWhiteSpace(dto.Email)
                    || !password.Contains(dto.Email, StringComparison.OrdinalIgnoreCase))))
            .WithMessage("Şifre kullanıcı adı veya e-posta adresini içeremez.");
    }
}
