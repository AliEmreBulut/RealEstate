using FluentValidation;
using RealEstate_Dapper_Api.Dtos.EmployeeDtos;

namespace RealEstate_Dapper_Api.Validators;

public sealed class CreateEmployeeValidator : AbstractValidator<CreateEmployeeDto>
{
    public CreateEmployeeValidator()
    {
        RuleFor(x => x.Name).NotEmpty().Length(2, 100);
        RuleFor(x => x.Title).NotEmpty().Length(2, 100);
        RuleFor(x => x.Mail).NotEmpty().MaximumLength(100).EmailAddress();
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().MaximumLength(20)
            .Matches(@"^\+?[0-9\s()-]{10,20}$");
        RuleFor(x => x.ImageUrl).MaximumLength(255);
    }
}
