using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Mufin.Application.Abstractions.Persistence;

namespace Mufin.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiServices(
            this IServiceCollection services,
            IConfiguration configuration,
            IHostEnvironment environment)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection") ??
                throw new InvalidOperationException("DefaultConnection bulunamadı.");

            services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

            services.AddScoped<IUnitOfWork>(serviceProvider =>
            serviceProvider.GetRequiredService<AppDbContext>());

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

            return services;

        }
    }
}
