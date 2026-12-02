using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebApplication1.Data;
using WebApplication1.Data.Interceptors;
using WebApplication1.Entities;
using WebApplication1.Filters;
using WebApplication1.Helper;
using WebApplication1.Middlewares;
using WebApplication1.Repositories;
using WebApplication1.Services;

namespace WebApplication1.Extensions
{
    public static class ApplicationServiceExtension
    {
        // Name of the CORS policy. Used by services.AddCors and app.UseCors in Program.cs.
        public const string CorsPolicyName = "ConfigurationOrigins";

        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            #region Session 01
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                var xmlFile = $"{typeof(ApplicationServiceExtension).Assembly.GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                options.IncludeXmlComments(xmlPath);
            });
            // Register DbContext as a Scoped Service in Inversion of Control (IoC)
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultSqlConnection"));
                options.AddInterceptors(new SoftDeleteInterceptor(), new CreatedAtInterceptor(), new ModifiedAtInterceptor());
            });
            #endregion

            #region Session 02
            // Register AutoMapper as a services in Inversion of Control (IoC)
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<ProductProfile>();
                cfg.AddProfile<CategoryProfile>();
                cfg.AddProfile<CustomerProfile>();
                cfg.AddProfile<OrderProfile>();
            });
            #endregion

            #region Session 03
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped(typeof(IGenericRepositroy<>), typeof(GenericRepository<>));
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IOrderDetailService, OrderDetailService>();
            #endregion

            #region Session 04
            // Middleware and filters are registered here so they can be used in the pipeline and as ServiceFilter attributes.
            services.AddTransient<RequestIdHeaderMiddleware>();

            services.AddScoped<ActionExecutionLoggingFilter>();
            services.AddScoped<ActionTimingFilter>();
            services.AddScoped<ExceptionHandlingFilter>();

            #region CORS
            var corsOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();

            services.AddCors(options =>
                options.AddPolicy(CorsPolicyName, policy =>
                {
                    // Only the origins listed in appsettings.json (Cors:AllowedOrigins) are allowed.
                    if (corsOrigins.Length > 0)
                    {
                        policy.WithOrigins(corsOrigins);
                    }

                    // Credentials stay disabled; only explicitly configured origins receive browser access.
                    policy.AllowAnyHeader().AllowAnyMethod();
                }));
            #endregion

            #endregion

            #region Session 05 Authentication
            services.AddDbContext<AuthenticationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("AuthenticationConnection")));

            services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<AuthenticationDbContext>()
                .AddDefaultTokenProviders();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
             .AddJwtBearer(options =>
             {
                 options.TokenValidationParameters = new TokenValidationParameters
                 {
                     ValidateIssuer = true,
                     ValidateAudience = true,
                     ValidateLifetime = true,
                     ValidateIssuerSigningKey = true,

                     ValidIssuer = configuration["Jwt:Issuer"],
                     ValidAudience = configuration["Jwt:Audience"],
                     IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
                 };
             });

            services.AddScoped<IJwtService, JwtService>();
            #endregion

            return services;
        }
    }
}
