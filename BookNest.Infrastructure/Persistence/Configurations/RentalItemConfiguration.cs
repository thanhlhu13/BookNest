using BookNest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookNest.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configures the database mapping for the RentalItem entity.
/// </summary>
public class RentalItemConfiguration : IEntityTypeConfiguration<RentalItem>
{
    public void Configure(EntityTypeBuilder<RentalItem> builder)
    {
        builder.ToTable("RentalItems");

        builder.HasKey(ri => ri.Id);

        builder.Property(ri => ri.RentalFee).HasPrecision(18, 2).IsRequired();

        builder.Property(ri => ri.Deposit).HasPrecision(18, 2).IsRequired();

        builder.Property(ri => ri.ReturnedAt);

        builder
            .HasOne(ri => ri.BookCopy)
            .WithMany()
            .HasForeignKey(ri => ri.BookCopyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(ri => ri.RentalId);

        builder.HasIndex(ri => ri.BookCopyId);
    }
}
