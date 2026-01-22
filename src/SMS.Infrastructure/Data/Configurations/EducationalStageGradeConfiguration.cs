using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class EducationalStageGradeConfiguration : IEntityTypeConfiguration<EducationalStageGrade>
{
    public void Configure(EntityTypeBuilder<EducationalStageGrade> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new { x.EducationalStageId, x.GradeNumber })
            .IsUnique();

        builder.HasOne(x => x.EducationalStage)
            .WithMany(s => s.Grades)
            .HasForeignKey(x => x.EducationalStageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
