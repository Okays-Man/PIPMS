using Application.Common.Caching;
using Application.Features.Lookups.Queries.GetReferenceData;
using Application.Features.Policies.Queries.GetPaginatedPolicies;
using Domain.Repositories;
using Domain.Services;
using Infrastructure.Caching;
using Infrastructure.Data;
using Infrastructure.Identity;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<OutboxState>();
            services.AddSingleton<OutboxTransactionInterceptor>();
            services.AddMemoryCache();

            services.AddDbContext<AppDbContext>((provider, options) =>
            {
                var interceptor = provider.GetRequiredService<OutboxTransactionInterceptor>();
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName))
                .AddInterceptors(interceptor);
            });

            services.AddIdentity<AppUser, AppRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredLength = 8;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Auth/Login";
                options.LogoutPath = "/Auth/Logout";
                options.AccessDeniedPath = "/Auth/AccessDenied";
            });

            var redisConnectionString = configuration["RedisConnection"];
            if (!string.IsNullOrWhiteSpace(redisConnectionString))
            {
                services.AddStackExchangeRedisCache(options => { options.Configuration = redisConnectionString; });
                services.AddSingleton<IConnectionMultiplexer>(sp => ConnectionMultiplexer.Connect(redisConnectionString));
                services.AddSingleton(sp => new Lazy<IConnectionMultiplexer>(() => sp.GetRequiredService<IConnectionMultiplexer>()));
            }
            else { services.AddDistributedMemoryCache(); }

            services.AddSingleton<ICacheService, RedisCacheService>();
            services.AddSingleton(TimeProvider.System);

            services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<AppDbContext>());

            services.AddScoped<IPolicyRepository, PolicyRepository>();
            services.AddScoped<IProvinceRepository, ProvinceRepository>();
            services.AddScoped<IDistrictRepository, DistrictRepository>();
            services.AddScoped<IMunicipalityRepository, MunicipalityRepository>();
            services.AddScoped<IPropertyTypeRepository, PropertyTypeRepository>();
            services.AddScoped<IConstructionTypeRepository, ConstructionTypeRepository>();
            services.AddScoped<IRiskTypeRepository, RiskTypeRepository>();

            services.AddScoped<ProvinceDeletionDomainService>();
            services.AddScoped<DistrictDeletionDomainService>();

            services.AddScoped<IPolicyDependencyValidator, PolicyDependencyValidator>();

            services.AddScoped<IReferenceDataQueryService, ReferenceDataQueryService>();
            services.AddScoped<IPolicyReadService, PolicyReadService>();

            services.AddHostedService<OutboxBackgroundService>();
            services.AddHostedService<OutboxPurgeBackgroundService>();

            return services;
        }
    }
}