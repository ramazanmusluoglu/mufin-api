using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mufin.Application.Common.Exceptions;

namespace Mufin.Api.Middleware
{
    public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            (int status, string title, string detail) = exception switch
            {
                NotFound404Exception => (404, "Kayıt Bulunamadı", exception.Message),
                Conflict409Exception => (409, "Kayıt Çakışması", exception.Message),
                Unauthorized401Exception => (401, "Kimlik Doğrulama Başarısız", exception.Message),
                Forbidden403Exception => (403, "Yetki Kısıtlaması", exception.Message),
                InvalidToken400Exception => (400, "Geçersiz Token", exception.Message),
                ArgumentException => (400, "Geçersiz İstek", exception.Message),

                _ => (500, "Sunucu Hatası", "Beklenmeyen bir hata oluştu")
            };

            if (status == StatusCodes.Status500InternalServerError)
            {
                logger.LogError(exception, "Beklenmeyen Hata! TraceId: {TraceId}", httpContext.TraceIdentifier);
            }

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            if (exception is ValidationException validationException)
            {
                problem.Extensions["errors"] = validationException.Errors.GroupBy(error => error.PropertyName).ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).Distinct().ToArray());
            }

            problem.Extensions["traceId"] = httpContext.TraceIdentifier;
            httpContext.Response.StatusCode = status;
            httpContext.Response.ContentType = "application/problem+json";

            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
            return true;

        }
    }
}
