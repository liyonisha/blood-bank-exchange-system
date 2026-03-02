using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using BloodBank.Infrastructure.Hubs;
using BloodBank.Infrastructure.Jobs;
using BloodBank.Infrastructure.Persistence;
using BloodBank.Infrastructure.Persistence.Repositories;
using BloodBank.Infrastructure.Persistence.Seed;
using BloodBank.Infrastructure.Services;
using Hangfire;
using Hangfire.MySql;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BloodBank.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var serverVersion = ServerVersion.AutoDetect(connectionString);

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(connectionString, serverVersion,
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)
                      .EnableRetryOnFailure(3)));

        services.AddIdentity<IdentityUser, IdentityRole>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        services.AddStackExchangeRedisCache(options =>
            options.Configuration = configuration.GetConnectionString("Redis"));

        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseStorage(new MySqlStorage(
                configuration.GetConnectionString("DefaultConnection"),
                new MySqlStorageOptions
                {
                    TablesPrefix = "Hangfire_",
                    QueuePollInterval = TimeSpan.FromSeconds(15),
                    JobExpirationCheckInterval = TimeSpan.FromHours(1),
                    CountersAggregateInterval = TimeSpan.FromMinutes(5),
                    PrepareSchemaIfNecessary = true
                })));

        services.AddHangfireServer();
        services.AddSignalR();

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IDonorRepository, DonorRepository>();
        services.AddScoped<IBloodInventoryRepository, BloodInventoryRepository>();
        services.AddScoped<IBloodRequestRepository, BloodRequestRepository>();
        services.AddScoped<IBloodUnitRepository, BloodUnitRepository>();

        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<ICacheService, RedisCacheService>();
        services.AddScoped<INotificationService, NotificationService>();

        services.AddScoped<BloodHubService>();
        services.AddScoped<InventoryCheckJob>();
        services.AddScoped<BloodExpiryJob>();
        services.AddScoped<AppointmentReminderJob>();
        services.AddScoped<DatabaseSeeder>();

        return services;
    }
}
