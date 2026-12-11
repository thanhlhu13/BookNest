using BookNest.Domain.Entities;
using BookNest.Domain.Enums;
using BookNest.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookNest.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configures the database mapping for the Rental entity.
/// </summary>
public class RentalConfiguration : IEntityTypeConfiguration<Rental>
{
    public void Configure(EntityTypeBuilder<Rental> builder)
    {
        builder.ToTable("Rentals");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.UserId).IsRequired().HasMaxLength(450);

        builder.Property(r => r.DeliveryMethod).IsRequired().HasConversion<int>();

        builder
            .Property(r => r.Status)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(RentalStatus.Pending);

        builder.Property(r => r.DeliveryAddress).HasMaxLength(500);

        builder.Property(r => r.DeliveryFee).HasPrecision(18, 2).HasDefaultValue(0);

        builder.Property(r => r.RequestedAt).IsRequired();

        builder.Property(r => r.ApprovedAt);

        builder.Property(r => r.RentalStartedAt);

        builder.Property(r => r.DueDate);

        builder.Property(r => r.ReturnedAt);

        builder.Property(r => r.UpdatedAt);

        builder
            .HasMany(r => r.RentalItems)
            .WithOne(ri => ri.Rental)
            .HasForeignKey(ri => ri.RentalId)
            .OnDelete(DeleteBehavior.Cascade);

        // The user relationship is configured without a Domain navigation property.
        builder
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => r.UserId);
        builder.HasIndex(r => r.Status);
        builder.HasIndex(r => r.RequestedAt);
    }
}
