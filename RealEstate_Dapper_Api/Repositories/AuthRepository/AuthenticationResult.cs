using RealEstate_Dapper_Api.Tools;

namespace RealEstate_Dapper_Api.Repositories.AuthRepository;

public enum AuthenticationStatus
{
    Success,
    InvalidCredentials,
    LockedOut,
    PasswordSetupRequired
}

public sealed record AuthenticationResult(
    AuthenticationStatus Status,
    GetCheckAppUserViewModel? User = null,
    TimeSpan? RetryAfter = null)
{
    public static AuthenticationResult Success(GetCheckAppUserViewModel user) =>
        new(AuthenticationStatus.Success, user);

    public static AuthenticationResult InvalidCredentials() =>
        new(AuthenticationStatus.InvalidCredentials);

    public static AuthenticationResult LockedOut(TimeSpan retryAfter) =>
        new(AuthenticationStatus.LockedOut, RetryAfter: retryAfter);

    public static AuthenticationResult PasswordSetupRequired() =>
        new(AuthenticationStatus.PasswordSetupRequired);
}
