using FluentValidation;
using RealEstate_Dapper_Api.Dtos.EmployeeDtos;

namespace RealEstate_Dapper_Api.Validators
{
    public class CreateEmployeeValidator : AbstractValidator<CreateEmployeeDto>
    {
        public CreateEmployeeValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.").MinimumLength(2).WithMessage("Name must be at least 2 characters.");
            RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required.");
            RuleFor(x => x.Mail).NotEmpty().WithMessage("Mail is required.").EmailAddress().WithMessage("Mail must be a valid email format.");
            RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("Phone Number is required.").Matches(@"^\d{11}$").WithMessage("Phone Number must be exactly 11 digits.");
            RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("Image Url is required.");
        }
    }
}
