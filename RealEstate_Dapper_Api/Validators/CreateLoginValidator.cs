using FluentValidation;
using RealEstate_Dapper_Api.Dtos.LoginDtos;

namespace RealEstate_Dapper_Api.Validators;

public sealed class CreateLoginValidator : AbstractValidator<CreateLoginDto>
{
    public CreateLoginValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Kullanıcı adı zorunludur.")
            .Length(3, 100).WithMessage("Kullanıcı adı 3-100 karakter arasında olmalıdır.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Şifre zorunludur.")
            .MaximumLength(72).WithMessage("Şifre en fazla 72 karakter olabilir.");
    }
}
