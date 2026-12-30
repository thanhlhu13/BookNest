using BookNest.Application.Interfaces;
using BookNest.Application.Interfaces.Repositories;
using BookNest.Application.Services;
using BookNest.Infrastructure.Persistence;
using BookNest.Infrastructure.Repositories;
using BookNest.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookNest.Infrastructure;

/// <summary>
/// Registers infrastructure services into the dependency injection container.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers infrastructure services.
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        // Register database context.
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
        );

        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IBookCopyRepository, BookCopyRepository>();
        services.AddScoped<IFileStorageService, FileStorageService>();
        services.AddScoped<IRentalRepository, RentalRepository>();
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<IAdminDashboardRepository, AdminDashboardRepository>();
        services.AddScoped<IAdminCustomerRepository, AdminCustomerRepository>();

        return services;
    }
}
