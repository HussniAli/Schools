using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class QuestionOptionConfiguration : IEntityTypeConfiguration<QuestionOption>
{
    public void Configure(EntityTypeBuilder<QuestionOption> builder)
    {
        builder.ToTable("QuestionOptions");
        
        builder.HasKey(qo => qo.Id);
        
        builder.Property(qo => qo.OptionText)
            .IsRequired()
            .HasMaxLength(500);
        
        builder.Property(qo => qo.Order)
            .IsRequired();
        
        builder.Property(qo => qo.IsCorrect)
            .IsRequired()
            .HasDefaultValue(false);
        
        builder.Property(qo => qo.CreatedAt)
            .IsRequired();
        
        builder.Property(qo => qo.CreatedBy)
            .HasMaxLength(100);
        
        builder.Property(qo => qo.ModifiedBy)
            .HasMaxLength(100);
        
        builder.Property(qo => qo.DeletedBy)
            .HasMaxLength(100);
        
        builder.Property(qo => qo.IsDeleted)
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(qo => qo.Question)
            .WithMany(q => q.QuestionOptions)
            .HasForeignKey(qo => qo.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Indexes
        builder.HasIndex(qo => qo.QuestionId);
        builder.HasIndex(qo => qo.Order);
        builder.HasIndex(qo => qo.IsDeleted);
        
        // Query filter for soft delete
        builder.HasQueryFilter(qo => !qo.IsDeleted);
    }
}
