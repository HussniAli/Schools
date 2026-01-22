using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class AttendanceHeaderConfiguration : IEntityTypeConfiguration<AttendanceHeader>
{
    public void Configure(EntityTypeBuilder<AttendanceHeader> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Section)
            .WithMany(x => x.AttendanceHeaders)
            .HasForeignKey(x => x.SectionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Semester)
            .WithMany()
            .HasForeignKey(x => x.SemesterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Teacher)
            .WithMany()
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.AttendanceDetails)
            .WithOne(x => x.AttendanceHeader)
            .HasForeignKey(x => x.AttendanceHeaderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
