using JobHubCQRS.Common.Mappings;
using JobHubCQRS.Common.UnitOfWork;
using JobHubCQRS.Data;
using JobHubCQRS.Repositories;
using JobHubCQRS.Repositories.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace JobHubCQRS.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // ===== API =====
            services.AddControllers();
            services.Configure<RouteOptions>(options => options.LowercaseUrls = true);
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            // ===== IDENTITY =====
            services.AddIdentity<Entities.Identity.AppUser, Entities.Identity.AppRole>()
                .AddEntityFrameworkStores<JobHubDbContext>()
                .AddDefaultTokenProviders();

            // ===== DATABASE =====
            services.AddDbContext<JobHubDbContext>(options =>
                options.UseNpgsql(
                    configuration.GetConnectionString("DefaultConnection"),
                    npgsql => npgsql.MigrationsAssembly(typeof(JobHubDbContext).Assembly.FullName)
                )
            );

            // ===== UNIT OF WORK & REPOSITORIES =====
            services.AddScoped<IUnitOfWork>(provider =>
                provider.GetRequiredService<JobHubDbContext>());
            
            services.AddScoped<IUserRepository, UserRepository>();

            // ===== AUTOMAPPER =====
            services.AddAutoMapper(cfg =>
                cfg.AddProfile<MappingProfile>());

            // ===== MEDIATR (CQRS) =====
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            return services;
        }
    }
}