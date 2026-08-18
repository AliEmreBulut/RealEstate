using FluentValidation;
using RealEstate_Dapper_Api.Dtos.ContactDtos;

namespace RealEstate_Dapper_Api.Validators;

public sealed class CreateContactValidator : AbstractValidator<CreateContactDto>
{
    public CreateContactValidator()
    {
        RuleFor(x => x.Name).NotEmpty().Length(2, 100);
        RuleFor(x => x.Email).NotEmpty().MaximumLength(100).EmailAddress();
        RuleFor(x => x.Subject).NotEmpty().Length(2, 200);
        RuleFor(x => x.Message).NotEmpty().Length(10, 4000);
    }
}
