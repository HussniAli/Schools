using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class ExamSectionConfiguration : IEntityTypeConfiguration<ExamSection>
{
    public void Configure(EntityTypeBuilder<ExamSection> builder)
    {
        builder.ToTable("ExamSections");
        
        // Composite primary key
        builder.HasKey(es => new { es.ExamId, es.SectionId });
        
        // Relationships
        builder.HasOne(es => es.Exam)
            .WithMany(e => e.ExamSections)
            .HasForeignKey(es => es.ExamId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(es => es.Section)
            .WithMany(s => s.ExamSections)
            .HasForeignKey(es => es.SectionId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Indexes
        builder.HasIndex(es => es.ExamId);
        builder.HasIndex(es => es.SectionId);
    }
}
