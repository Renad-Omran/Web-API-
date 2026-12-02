using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Extensions;
using WebApplication1.Helper;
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
            #region Session 04 - Middlewares

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseMiddleware<RequestTimingMiddleware>();
            app.UseMiddleware<RequestIdHeaderMiddleware>();
            //app.UseMiddleware<RateLimitingMiddleware>();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
            app.UseSwaggerUI();
            }

            //app.Run(async context =>
            //{
            //    await context.Response.WriteAsync("Short-Circut Middleware");
            //});

            //app.Use(async (context, next) =>
            //{
            //    Console.WriteLine("Work that can write to the response. (1)");
            //    await next.Invoke(context);
            //    Console.WriteLine("Work that doesn't write to the reponse. (1)");
            //});
            //app.Use(async (context, next) =>
            //{
            //    Console.WriteLine("Work that can write to the response. (2)");
            //    await next.Invoke(context);
            //    Console.WriteLine("Work that doesn't write to the reponse. (2)");
            //});

            //app.Run(async context =>
            //{
            //    await context.Response.WriteAsync("Hello World!");
            //}); 
            #endregion

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
