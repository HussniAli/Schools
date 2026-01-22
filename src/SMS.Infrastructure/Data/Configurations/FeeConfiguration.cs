using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class FeeConfiguration : IEntityTypeConfiguration<Fee>
{
    public void Configure(EntityTypeBuilder<Fee> builder)
    {
        builder.ToTable("Fees");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.NameAr)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(f => f.NameEn)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(f => f.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(f => f.FeeType)
            .IsRequired();

        // Indexes
        builder.HasIndex(f => f.FeeType);
        builder.HasIndex(f => f.IsActive);
    }
}
