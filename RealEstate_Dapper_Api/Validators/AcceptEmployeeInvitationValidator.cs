using FluentValidation;
using RealEstate_Dapper_Api.Dtos.EmployeeDtos;

namespace RealEstate_Dapper_Api.Validators;

public sealed class AcceptEmployeeInvitationValidator : AbstractValidator<AcceptEmployeeInvitationDto>
{
    public AcceptEmployeeInvitationValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("Davet kodu zorunludur.")
            .MaximumLength(200).WithMessage("Davet kodu geçersizdir.");

        RuleFor(x => x.Password).ApplyStrongPasswordPolicy();

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password).WithMessage("Şifreler eşleşmiyor.");
    }
}
