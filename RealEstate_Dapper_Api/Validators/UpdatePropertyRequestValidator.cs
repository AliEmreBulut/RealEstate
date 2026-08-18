using FluentValidation;
using RealEstate_Dapper_Api.Dtos.PropertyRequestDtos;

namespace RealEstate_Dapper_Api.Validators;

public sealed class UpdatePropertyRequestValidator : AbstractValidator<UpdatePropertyRequestDto>
{
    private static readonly string[] AllowedStatuses =
        ["Pending", "Approved", "Rejected", "Beklemede", "Onaylandı", "Reddedildi"];

    public UpdatePropertyRequestValidator()
    {
        RuleFor(x => x.PropertyRequestId).GreaterThan(0);
        RuleFor(x => x.NameSurname).NotEmpty().Length(2, 100);
        RuleFor(x => x.Email).NotEmpty().MaximumLength(100).EmailAddress();
        RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(20).Matches(@"^\+?[0-9\s()-]{10,20}$");
        RuleFor(x => x.Title).NotEmpty().Length(5, 150);
        RuleFor(x => x.Description).NotEmpty().Length(10, 2000);
        RuleFor(x => x.Price).GreaterThan(0).When(x => x.Price.HasValue);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.District).NotEmpty().MaximumLength(100);
        RuleFor(x => x.CategoryID).GreaterThan(0);
        RuleFor(x => x.Status).Must(status => AllowedStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Geçersiz talep durumu.");
    }
}
