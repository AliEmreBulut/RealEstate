using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using RealEstate_Dapper_Api.Extensions;
using RealEstate_Dapper_Api.Middlewares;
using RealEstate_Dapper_Api.Services;
using RealEstate_Dapper_Api.Tools;
using System.Text;
using System.Security.Claims;
using Dapper;
using RealEstate_Dapper_Api.Models.DapperContext;
using RealEstate_Dapper_Api.Enums;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation().AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddRepositoryServices();
builder.Services.AddHostedService<NotificationCleanupBackgroundService>();

var jwtSettings = builder.Configuration
    .GetSection(JwtSettings.SectionName)
    .Get<JwtSettings>() ?? new JwtSettings();
jwtSettings.Validate();

builder.Services.AddSingleton(jwtSettings);
builder.Services.AddSingleton<JwtTokenGenerator>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.ValidIssuer,
            ValidAudience = jwtSettings.ValidAudience,
            ClockSkew = TimeSpan.FromMinutes(1),
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key))
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var userIdValue = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                var versionValue = context.Principal?.FindFirstValue("auth_version");
                var tokenRole = context.Principal?.FindFirstValue(ClaimTypes.Role);
                if (!int.TryParse(userIdValue, out var userId)
                    || !int.TryParse(versionValue, out var tokenVersion))
                {
                    context.Fail("Geçersiz oturum bilgisi.");
                    return;
                }

                var dbContext = context.HttpContext.RequestServices.GetRequiredService<Context>();
                using var connection = dbContext.CreateConnection();
                var state = await connection.QuerySingleOrDefaultAsync<AuthState>(
                    "SELECT IsActive, AuthVersion, RoleType FROM AppUser WHERE UserId = @userId",
                    new { userId }
                );
                var currentRole = state is null ? null : ((RoleType)state.RoleType).ToString();
                if (state is null || !state.IsActive || state.AuthVersion != tokenVersion
                    || !string.Equals(currentRole, tokenRole, StringComparison.Ordinal))
                {
                    context.Fail("Oturum artık geçerli değil.");
                }
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

builder.Services.AddRateLimiter(options =>
{
    AddIpFixedWindowPolicy(options, "Login", permitLimit: 10, window: TimeSpan.FromMinutes(1));
    AddIpFixedWindowPolicy(options, "Register", permitLimit: 5, window: TimeSpan.FromMinutes(10));
    AddIpFixedWindowPolicy(options, "Contact", permitLimit: 10, window: TimeSpan.FromMinutes(10));

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, cancellationToken) =>
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            context.HttpContext.Response.Headers.RetryAfter = Math.Ceiling(retryAfter.TotalSeconds).ToString();

        await context.HttpContext.Response.WriteAsJsonAsync(
            new { message = "Çok fazla istek gönderildi. Lütfen daha sonra tekrar deneyin." },
            cancellationToken);
    };
});

var allowedCorsOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();
foreach (var origin in allowedCorsOrigins)
{
    if (origin.Contains('*', StringComparison.Ordinal)
        || !Uri.TryCreate(origin, UriKind.Absolute, out var uri)
        || uri.Scheme is not ("http" or "https")
        || uri.AbsolutePath != "/")
    {
        throw new InvalidOperationException(
            $"Cors:AllowedOrigins yalnızca tam http/https origin değerleri içerebilir: {origin}");
    }
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        if (allowedCorsOrigins.Length > 0)
            policy.WithOrigins(allowedCorsOrigins).AllowAnyHeader().AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<GlobalExceptionMiddleware>();

app.Use(async (context, next) =>
{
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Append("X-Frame-Options", "SAMEORIGIN");
    context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
    context.Response.Headers.Append("Permissions-Policy", "geolocation=(), camera=(), microphone=()");
    await next();
});

app.UseRouting();

app.UseCors("CorsPolicy");

app.UseRateLimiter();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

static void AddIpFixedWindowPolicy(
    RateLimiterOptions options,
    string policyName,
    int permitLimit,
    TimeSpan window)
{
    options.AddPolicy(policyName, httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = window,
                QueueLimit = 0,
                AutoReplenishment = true
            }));
}

internal sealed class AuthState
{
    public bool IsActive { get; set; }
    public int AuthVersion { get; set; }
    public byte RoleType { get; set; }
}

public partial class Program;
