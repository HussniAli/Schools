using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class StudentEmergencyContactConfiguration : IEntityTypeConfiguration<StudentEmergencyContact>
{
    public void Configure(EntityTypeBuilder<StudentEmergencyContact> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Relation)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Phone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.Address)
            .HasMaxLength(500);

        builder.HasOne(x => x.Student)
            .WithOne(x => x.EmergencyContact)
            .HasForeignKey<StudentEmergencyContact>(x => x.StudentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
