using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class FeePlanConfiguration : IEntityTypeConfiguration<FeePlan>
{
    public void Configure(EntityTypeBuilder<FeePlan> builder)
    {
        builder.ToTable("FeePlans");

        builder.HasKey(fp => fp.Id);

        builder.Property(fp => fp.TotalAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(fp => fp.DiscountAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(fp => fp.NetAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(fp => fp.InstallmentsCount)
            .IsRequired();

        builder.Property(fp => fp.FirstDueDate)
            .IsRequired();

        // Relationships
        builder.HasOne(fp => fp.Student)
            .WithMany()
            .HasForeignKey(fp => fp.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(fp => fp.AcademicYear)
            .WithMany()
            .HasForeignKey(fp => fp.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(fp => new { fp.StudentId, fp.AcademicYearId });
        builder.HasIndex(fp => fp.AcademicYearId);
    }
}
