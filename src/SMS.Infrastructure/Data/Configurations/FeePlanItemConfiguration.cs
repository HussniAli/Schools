using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class FeePlanItemConfiguration : IEntityTypeConfiguration<FeePlanItem>
{
    public void Configure(EntityTypeBuilder<FeePlanItem> builder)
    {
        builder.ToTable("FeePlanItems");

        builder.HasKey(fpi => fpi.Id);

        builder.Property(fpi => fpi.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        // Relationships
        builder.HasOne(fpi => fpi.FeePlan)
            .WithMany(fp => fp.FeePlanItems)
            .HasForeignKey(fpi => fpi.FeePlanId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(fpi => fpi.Fee)
            .WithMany()
            .HasForeignKey(fpi => fpi.FeeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(fpi => fpi.FeePlanId);
        builder.HasIndex(fpi => fpi.FeeId);
    }
}
