using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.OpenApi;
using Mufin.Api.Middleware;
using Mufin.Application.Abstractions.Authentication;
using Mufin.Application.Abstractions.Persistence;
using Mufin.Application.Features.Authentication;
using Mufin.Infrastructure.Authentication;
using Mufin.Infrastructure.Persistence;
using Mufin.Infrastructure.Persistence.Repositories;

namespace Mufin.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiServices(
            this IServiceCollection services,
            IConfiguration configuration,
            IHostEnvironment environment)
        {
            services.AddExceptionHandler<GlobalExceptionHandler>();

            string connectionString = configuration.GetConnectionString("DefaultConnection") ??
                throw new InvalidOperationException("DefaultConnection bulunamadı.");

            services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

            services.AddScoped<IUnitOfWork>(serviceProvider =>
            serviceProvider.GetRequiredService<AppDbContext>());

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IPasswordHasher, AspNetCorePasswordHasher>();

            services.AddScoped<IValidator<RegisterCommand>, RegisterValidator>();
            services.AddScoped<RegisterHandler>();


            services.AddControllers();
            services.AddProblemDetails();

            services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer((document, context, cancellationToken) =>
                {
                    document.Info = new OpenApiInfo
                    {
                        Title = "Mufin API",
                        Version = "v1",
                        Description = "Mufin API dokümantasyonu"
                    };

                    return Task.CompletedTask;
                });
            });

            const string frontendPolicy = "Frontend";
            string[] origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

            services.AddCors(options =>
            {
                options.AddPolicy(frontendPolicy, policy =>
                {
                    policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod();
                });
            });

            services.AddHealthChecks()
                .AddCheck(
                "self",
                () => HealthCheckResult.Healthy(),
                tags: ["live", "ready"])
                .AddDbContextCheck<AppDbContext>("sql-server", tags: ["ready"]);

            return services;

        }
    }
}
