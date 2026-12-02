
using LibrarySystem.Api.Data;
using LibrarySystem.Api.Extensions;
using LibrarySystem.Api.Filters;
using LibrarySystem.Api.Identity;
using LibrarySystem.Api.Middlewares;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using ServiceCollectionExtensions = LibrarySystem.Api.Extensions.ServiceCollectionExtensions;

namespace LibrarySystem.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // ==========================================
        // 1. Controllers + Global Action Filter
        // ==========================================

        builder.Services.AddControllers(options =>
        {
            options.Filters.AddService<ActionLoggingFilter>();
        });

        // ==========================================
        // 2. OpenAPI + Swagger
        // ==========================================

        builder.Services.AddOpenApi();

        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition(
                "Bearer",
                new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Enter your JWT token."
                });

            options.AddSecurityRequirement(document =>
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(
                        "Bearer", document)] = []
                });
        });

        // ==========================================
        // 3. Register Application Services
        // ==========================================

        builder.Services.AddLibrarySystem(
            builder.Configuration);

        // ==========================================
        // 4. Logging
        // ==========================================

        builder.Logging.ClearProviders();

        builder.Logging.AddConsole();

        builder.Logging.AddDebug();

        // ==========================================
        // 5. Build Application
        // ==========================================

        var app = builder.Build();

        // ==========================================
        // 6. Development Configuration
        // ==========================================

        if (app.Environment.IsDevelopment())
        {
            // Enable OpenAPI and Swagger
            app.MapOpenApi();

            app.UseSwagger();

            app.UseSwaggerUI();

            // Apply database migrations
            await using var scope =
                app.Services.CreateAsyncScope();

            var services = scope.ServiceProvider;

            var dbContext =
                services.GetRequiredService<LibraryDbContext>();

            await dbContext.Database.MigrateAsync();
        }

        // ==========================================
        // 7. Seed Identity Roles and Admin
        // ==========================================

        await using (var scope =
            app.Services.CreateAsyncScope())
        {
            await IdentitySeeder.SeedAsync(
                scope.ServiceProvider,
                app.Configuration);
        }

        // ==========================================
        // 8. Custom Middlewares
        // ==========================================

        app.UseMiddleware<RequestLoggingMiddleware>();

        app.UseMiddleware<ExceptionHandlingMiddleware>();

        // ==========================================
        // 9. HTTPS Redirection
        // ==========================================

        if (!app.Configuration.GetValue<bool>(
                "DisableHttpsRedirection"))
        {
            app.UseHttpsRedirection();
        }

        // ==========================================
        // 10. Routing
        // ==========================================

        app.UseRouting();

        // ==========================================
        // 11. CORS
        // ==========================================

        app.UseCors(
            ServiceCollectionExtensions.FrontendCorsPolicy);

        // ==========================================
        // 12. Authentication & Authorization
        // ==========================================

        app.UseAuthentication();

        app.UseAuthorization();

        // ==========================================
        // 13. Map Controllers
        // ==========================================

        app.MapControllers();

        // ==========================================
        // 14. Run Application
        // ==========================================

        await app.RunAsync();
    }
}
