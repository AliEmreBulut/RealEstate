namespace RealEstate_Dapper_Api.Tools;

public sealed class JwtSettings
{
    public const string SectionName = "JwtSettings";

    public string ValidIssuer { get; init; } = string.Empty;
    public string ValidAudience { get; init; } = string.Empty;
    public string Key { get; init; } = string.Empty;
    public int ExpireMinutes { get; init; } = 60;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(ValidIssuer))
            throw new InvalidOperationException("JwtSettings:ValidIssuer yapılandırılmalıdır.");

        if (string.IsNullOrWhiteSpace(ValidAudience))
            throw new InvalidOperationException("JwtSettings:ValidAudience yapılandırılmalıdır.");

        if (System.Text.Encoding.UTF8.GetByteCount(Key) < 32)
            throw new InvalidOperationException(
                "JwtSettings:Key en az 32 bayt olmalı ve User Secrets, ortam değişkeni veya Key Vault üzerinden sağlanmalıdır."
            );

        if (ExpireMinutes is < 5 or > 1440)
            throw new InvalidOperationException("JwtSettings:ExpireMinutes 5 ile 1440 arasında olmalıdır.");
    }
}
