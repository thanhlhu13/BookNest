
using BookNest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookNest.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configures the CartItem entity.
/// </summary>
public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.ToTable("CartItems", table =>
        {
            table.HasCheckConstraint(
                "CK_CartItems_Quantity",
                "[Quantity] > 0");
        });

        builder.HasKey(ci => ci.Id);

        builder.Property(ci => ci.Quantity).IsRequired();

        builder.Property(ci => ci.CreatedAt).IsRequired();

        builder.Property(ci => ci.UpdatedAt);

        builder.HasIndex(ci => new { ci.CartId, ci.BookId })
            .IsUnique();

        builder.HasOne(ci => ci.Book)
            .WithMany()
            .HasForeignKey(ci => ci.BookId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
