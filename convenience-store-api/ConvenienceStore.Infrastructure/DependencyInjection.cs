using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;  
using ConvenienceStore.Application.Interfaces;
using ConvenienceStore.Application.Mappings;
using ConvenienceStore.Domain.Interfaces;
using ConvenienceStore.Infrastructure.Data;
using ConvenienceStore.Infrastructure.Repositories;
using ConvenienceStore.Infrastructure.Services;

namespace ConvenienceStore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        // DbContext - Oracle
        services.AddDbContext<AppDbContext>(options =>
            options.UseOracle(
                configuration.GetConnectionString("OracleDb"),
                oracleOptions =>
                {
                    oracleOptions.MigrationsAssembly(
                        typeof(AppDbContext).Assembly.FullName);
                    oracleOptions.UseOracleSQLCompatibility(
                        OracleSQLCompatibility.DatabaseVersion19);
                }));

        // Repositories
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        // Services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IFlashSaleService, FlashSaleService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<ICouponService, CouponService>();
        services.AddScoped<IWishlistService, WishlistService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IReportService, ReportService>();

        // AutoMapper - Tuong thich AutoMapper 16.x
        // Constructor yeu cau 2 tham so: Action<IMapperConfigurationExpression> + ILoggerFactory
        services.AddSingleton<AutoMapper.IConfigurationProvider>(sp =>
        {
            var loggerFactory = sp.GetRequiredService<ILoggerFactory>();
            return new AutoMapper.MapperConfiguration(
                cfg => { cfg.AddProfile<AutoMapperProfile>(); },
                loggerFactory);
        });

        services.AddScoped<AutoMapper.IMapper>(sp =>
            new AutoMapper.Mapper(
                sp.GetRequiredService<AutoMapper.IConfigurationProvider>(),
                sp.GetService));

        return services;
    }
}
