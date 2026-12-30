namespace BookNest.Application.DTOs.Dashboard;

/// <summary>
/// Contains customer information for admin management.
/// </summary>
public class AdminCustomerDto
{
    public string Id { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public bool IsLockedOut { get; set; }
}