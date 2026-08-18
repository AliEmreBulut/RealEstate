using FluentValidation;
using RealEstate_Dapper_Api.Dtos.AppUserDtos;

namespace RealEstate_Dapper_Api.Validators;

public sealed class UpdateAppUserValidator : AbstractValidator<UpdateAppUserDto>
{
    public UpdateAppUserValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.NameSurname).NotEmpty().Length(2, 100);
        RuleFor(x => x.Email).NotEmpty().MaximumLength(100).EmailAddress();
        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20)
            .Matches(@"^\+?[0-9\s()-]{10,20}$")
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

        RuleFor(x => x.Password!)
            .ApplyStrongPasswordPolicy()
            .When(x => !string.IsNullOrWhiteSpace(x.Password));
    }
}
