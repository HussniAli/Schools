using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class FeePlanInstallmentConfiguration : IEntityTypeConfiguration<FeePlanInstallment>
{
    public void Configure(EntityTypeBuilder<FeePlanInstallment> builder)
    {
        builder.ToTable("FeePlanInstallments");

        builder.HasKey(fpi => fpi.Id);

        builder.Property(fpi => fpi.Number)
            .IsRequired();

        builder.Property(fpi => fpi.DueDate)
            .IsRequired();

        builder.Property(fpi => fpi.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(fpi => fpi.Status)
            .IsRequired();

        // Relationships
        builder.HasOne(fpi => fpi.FeePlan)
            .WithMany(fp => fp.Installments)
            .HasForeignKey(fpi => fpi.FeePlanId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(fpi => fpi.FeePlanId);
        builder.HasIndex(fpi => fpi.DueDate);
        builder.HasIndex(fpi => fpi.Status);
    }
}
