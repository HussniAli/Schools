using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class ParentStudentConfiguration : IEntityTypeConfiguration<ParentStudent>
{
    public void Configure(EntityTypeBuilder<ParentStudent> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.RelationshipType)
            .HasMaxLength(50);

        // Composite unique index to prevent duplicate parent-student relationships
        builder.HasIndex(x => new { x.ParentId, x.StudentId })
            .IsUnique();

        builder.HasOne(x => x.Parent)
            .WithMany(x => x.ParentStudents)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Student)
            .WithMany(x => x.ParentStudents)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
