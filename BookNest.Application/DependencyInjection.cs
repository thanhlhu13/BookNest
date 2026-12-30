using BookNest.Application.Interfaces;
using BookNest.Application.Services;
using BookNest.Application.Services.Dashboard;
using Microsoft.Extensions.DependencyInjection;

namespace BookNest.Application;

/// <summary>
/// Registers application layer services.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IBookCopyService, BookCopyService>();
        services.AddScoped<IRentalService, RentalService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IAdminDashboardService, AdminDashboardService>();
        services.AddScoped<IAdminCustomerService, AdminCustomerService>();

        return services;
    }
}
