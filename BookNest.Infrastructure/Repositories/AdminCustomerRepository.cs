using BookNest.Application.DTOs.Dashboard;
using BookNest.Application.Interfaces;
using BookNest.Domain.Constants;
using BookNest.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace BookNest.Infrastructure.Repositories;

/// <summary>
/// Provides customer data access for administrators.
/// </summary>
public class AdminCustomerRepository : IAdminCustomerRepository
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminCustomerRepository(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    /// <summary>
    /// Gets customers with optional search criteria.
    /// </summary>
    public async Task<List<AdminCustomerDto>> GetCustomersAsync(string? search)
    {
        var users = await _userManager.GetUsersInRoleAsync(RoleConstants.Customer);
        var query = users.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();

            query = query.Where(user =>
                (user.FullName != null &&
                 user.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                ||
                (user.Email != null &&
                 user.Email.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                ||
                (user.UserName != null &&
                 user.UserName.Contains(keyword, StringComparison.OrdinalIgnoreCase)));
        }

        var result = new List<AdminCustomerDto>();

        foreach (var user in query.OrderBy(user => user.FullName))
        {
            result.Add(new AdminCustomerDto
            {
                Id = user.Id,
                FullName = user.FullName,
                UserName = user.UserName,
                Email = user.Email,
                IsLockedOut = await _userManager.IsLockedOutAsync(user)
            });
        }

        return result;
    }

    /// <summary>
    /// Gets customer details by account ID.
    /// </summary>
    public async Task<AdminCustomerDetailsDto?> GetCustomerByIdAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null ||
            !await _userManager.IsInRoleAsync(user, RoleConstants.Customer))
        {
            return null;
        }

        return new AdminCustomerDetailsDto
        {
            Id = user.Id,
            FullName = user.FullName,
            UserName = user.UserName,
            Email = user.Email,
            IsLockedOut = await _userManager.IsLockedOutAsync(user)
        };
    }

    /// <summary>
    /// Locks a customer account.
    /// </summary>
    public async Task<bool> LockCustomerAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null ||
            !await _userManager.IsInRoleAsync(user, RoleConstants.Customer))
        {
            return false;
        }

        var enabledResult = await _userManager.SetLockoutEnabledAsync(user, true);

        if (!enabledResult.Succeeded)
        {
            return false;
        }

        var lockResult = await _userManager.SetLockoutEndDateAsync(
            user,
            DateTimeOffset.MaxValue);

        if (!lockResult.Succeeded)
        {
            return false;
        }

        var stampResult = await _userManager.UpdateSecurityStampAsync(user);

        return stampResult.Succeeded;
    }

    /// <summary>
    /// Unlocks a customer account.
    /// </summary>
    public async Task<bool> UnlockCustomerAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null ||
            !await _userManager.IsInRoleAsync(user, RoleConstants.Customer))
        {
            return false;
        }

        var unlockResult = await _userManager.SetLockoutEndDateAsync(user, null);

        if (!unlockResult.Succeeded)
        {
            return false;
        }

        var resetResult = await _userManager.ResetAccessFailedCountAsync(user);

        if (!resetResult.Succeeded)
        {
            return false;
        }

        var stampResult = await _userManager.UpdateSecurityStampAsync(user);

        return stampResult.Succeeded;
    }
}