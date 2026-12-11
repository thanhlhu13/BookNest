using BookNest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookNest.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configures the RentalRequestItem entity.
/// </summary>
public class RentalRequestItemConfiguration : IEntityTypeConfiguration<RentalRequestItem>
{
    public void Configure(EntityTypeBuilder<RentalRequestItem> builder)
    {
        builder.ToTable("RentalRequestItems");

        builder.HasKey(rri => rri.Id);

        builder.Property(rri => rri.Quantity).IsRequired();

        builder
            .HasOne(rri => rri.Rental)
            .WithMany(r => r.RentalRequestItems)
            .HasForeignKey(rri => rri.RentalId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(rri => rri.Book)
            .WithMany()
            .HasForeignKey(rri => rri.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(rri => rri.RentalId);
        builder.HasIndex(rri => rri.BookId);
    }
}
