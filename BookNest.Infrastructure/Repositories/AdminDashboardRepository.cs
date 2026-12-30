using BookNest.Application.DTOs.Dashboard;
using BookNest.Application.Interfaces.Repositories;
using BookNest.Domain.Constants;
using BookNest.Domain.Enums;
using BookNest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Infrastructure.Repositories;

/// <summary>
/// Provides data access for the admin dashboard.
/// </summary>
public class AdminDashboardRepository : IAdminDashboardRepository
{
    private readonly ApplicationDbContext _context;

    public AdminDashboardRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets summary statistics from the database.
    /// </summary>
    public async Task<AdminDashboardDto> GetSummaryAsync()
    {
        var customerRoleId = await _context.Roles
            .AsNoTracking()
            .Where(role => role.Name == RoleConstants.Customer)
            .Select(role => role.Id)
            .FirstOrDefaultAsync();

        var totalCustomers = customerRoleId == null
            ? 0
            : await _context.UserRoles.CountAsync(
                userRole => userRole.RoleId == customerRoleId);

        return new AdminDashboardDto
        {
            TotalBooks = await _context.Books
                .CountAsync(book => !book.IsDeleted),

            TotalBookCopies = await _context.BookCopies
                .CountAsync(),

            AvailableCopies = await _context.BookCopies
                .CountAsync(copy =>
                    copy.Status == BookCopyStatus.Available),

            ActiveRentals = await _context.Rentals
                .CountAsync(rental =>
                    rental.Status == RentalStatus.Active),

            PendingRentals = await _context.Rentals
                .CountAsync(rental =>
                    rental.Status == RentalStatus.Pending),

            TotalCustomers = totalCustomers
        };
    }
}