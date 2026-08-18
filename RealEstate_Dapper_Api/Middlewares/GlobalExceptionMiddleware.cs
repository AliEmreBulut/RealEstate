using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace RealEstate_Dapper_Api.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private const string CorrelationHeader = "X-Correlation-ID";
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IWebHostEnvironment _env;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IWebHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var correlationId = GetCorrelationId(context);
            context.TraceIdentifier = correlationId;
            context.Response.OnStarting(() =>
            {
                context.Response.Headers[CorrelationHeader] = correlationId;
                return Task.CompletedTask;
            });

            using (_logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = correlationId }))
            {
                try
                {
                    await _next(context);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "İstek işlenirken hata oluştu. CorrelationId: {CorrelationId}, Path: {Path}",
                        correlationId,
                        context.Request.Path
                    );

                    if (context.Response.HasStarted)
                        throw;

                    await HandleExceptionAsync(context, ex, _env, correlationId);
                }
            }
        }

        private static Task HandleExceptionAsync(
            HttpContext context,
            Exception exception,
            IWebHostEnvironment env,
            string correlationId
        )
        {
            var (statusCode, title) = exception switch
            {
                ArgumentException => (StatusCodes.Status400BadRequest, "Geçersiz istek"),
                BadHttpRequestException => (StatusCodes.Status400BadRequest, "Geçersiz istek"),
                UnauthorizedAccessException => (StatusCodes.Status403Forbidden, "Erişim reddedildi"),
                KeyNotFoundException => (StatusCodes.Status404NotFound, "Kayıt bulunamadı"),
                SqlException sqlException when sqlException.Number is 2601 or 2627 =>
                    (StatusCodes.Status409Conflict, "Yinelenen kayıt"),
                _ => (StatusCodes.Status500InternalServerError, "Beklenmeyen sunucu hatası")
            };

            var detail = exception is SqlException { Number: 2601 or 2627 }
                ? "Aynı benzersiz bilgilerle başka bir kayıt zaten mevcut."
                : statusCode == StatusCodes.Status500InternalServerError && !env.IsDevelopment()
                    ? "Sunucu tarafında beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyiniz."
                    : exception.Message;

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path
            };
            problem.Extensions["traceId"] = correlationId;

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";
            return context.Response.WriteAsJsonAsync(problem);
        }

        private static string GetCorrelationId(HttpContext context)
        {
            var suppliedId = context.Request.Headers[CorrelationHeader].FirstOrDefault();
            return !string.IsNullOrWhiteSpace(suppliedId)
                && suppliedId.Length <= 128
                && suppliedId.All(character =>
                    char.IsAsciiLetterOrDigit(character) || character is '-' or '_' or '.'
                )
                ? suppliedId
                : Guid.NewGuid().ToString("N");
        }
    }
}
