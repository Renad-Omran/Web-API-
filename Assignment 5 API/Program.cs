using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Entities;
using WebApplication1.Extensions;
using WebApplication1.Middlewares;

namespace WebApplication1
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            // Inversion of Control (IoC)
            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddServices(builder.Configuration);
            var app = builder.Build();

            #region Session 02 - Seeding

            // Automatic Migration
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var loggerFactory = services.GetRequiredService<ILoggerFactory>();

            try
            {
                using var dbContext = services.GetRequiredService<ApplicationDbContext>();
                await dbContext.Database.MigrateAsync();
                await StoreContextSeeding.SeedAsync(dbContext, app.Environment.ContentRootPath);
            }
            catch (Exception ex)
            {
                var logger = loggerFactory.CreateLogger<Program>();
                logger.LogError(ex, ex.Message);
            }

            #endregion

            #region Session 05 - Identity (roles and admin user)

            try
            {
                var authDbContext = services.GetRequiredService<AuthenticationDbContext>();
                await authDbContext.Database.MigrateAsync();

                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
                await IdentitySeeding.SeedAsync(roleManager, userManager, builder.Configuration);
            }
            catch (Exception ex)
            {
                var logger = loggerFactory.CreateLogger<Program>();
                logger.LogError(ex, ex.Message);
            }

            #endregion

            #region Session 04 - Middlewares

            // Order matters: the exception middleware must be first so it wraps everything after it.
            app.UseMiddleware<ExceptionHandlingMiddleware>();
            app.UseMiddleware<RequestTimingMiddleware>();
            app.UseMiddleware<RequestIdHeaderMiddleware>();
            // app.UseMiddleware<RateLimitingMiddleware>();   // disabled: see README

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            #endregion

            app.UseHttpsRedirection();

            #region Session 04 - CORS

            app.UseCors(ApplicationServiceExtension.CorsPolicyName);

            #endregion

            #region Session 05 - Authentication and Authorization

            // Authentication must come before Authorization, and both after CORS.
            app.UseAuthentication();
            app.UseAuthorization();

            #endregion

            app.MapControllers();

            app.Run();
        }
    }
}
