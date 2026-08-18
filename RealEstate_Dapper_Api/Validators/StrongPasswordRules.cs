using FluentValidation;
using System.Text;

namespace RealEstate_Dapper_Api.Validators;

public static class StrongPasswordRules
{
    private static readonly HashSet<string> CommonPasswords = new(StringComparer.OrdinalIgnoreCase)
    {
        "123456", "12345678", "123456789", "password", "password1", "qwerty",
        "qwerty123", "admin", "admin123", "welcome", "letmein", "realestate"
    };

    public static IRuleBuilderOptions<T, string> ApplyStrongPasswordPolicy<T>(
        this IRuleBuilder<T, string> rule)
    {
        return rule
            .NotEmpty().WithMessage("Şifre zorunludur.")
            .MinimumLength(12).WithMessage("Şifre en az 12 karakter olmalıdır.")
            .MaximumLength(72).WithMessage("Şifre en fazla 72 karakter olabilir.")
            .Must(password => Encoding.UTF8.GetByteCount(password ?? string.Empty) <= 72)
                .WithMessage("Şifre UTF-8 olarak en fazla 72 byte olabilir.")
            .Matches("[A-Z]").WithMessage("Şifre en az bir büyük harf içermelidir.")
            .Matches("[a-z]").WithMessage("Şifre en az bir küçük harf içermelidir.")
            .Matches("[0-9]").WithMessage("Şifre en az bir rakam içermelidir.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Şifre en az bir özel karakter içermelidir.")
            .Must(password => !CommonPasswords.Contains(password ?? string.Empty))
                .WithMessage("Bu şifre çok yaygın olduğu için kullanılamaz.");
    }
}
