using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(x => x.StudentNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.SecondName)
            .HasMaxLength(100);

        builder.Property(x => x.ThirdName)
            .HasMaxLength(100);

        builder.Property(x => x.FourthName)
            .HasMaxLength(100);

        builder.Property(x => x.NationalId)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.BirthPlace)
            .HasMaxLength(100);

        builder.Property(x => x.IdNumber)
            .HasMaxLength(50);

        builder.Property(x => x.IdIssuePlace)
            .HasMaxLength(100);

        builder.Property(x => x.District)
            .HasMaxLength(100);

        builder.Property(x => x.Street)
            .HasMaxLength(100);

        builder.Property(x => x.Building)
            .HasMaxLength(50);

        builder.Property(x => x.Apartment)
            .HasMaxLength(50);

        builder.Property(x => x.PhotoUrl)
            .HasMaxLength(500);

        builder.Property(x => x.FullNameIndex)
            .HasMaxLength(500);

        builder.HasIndex(x => x.NationalId)
            .IsUnique();

        builder.HasIndex(x => x.StudentNumber)
            .IsUnique();

        builder.HasIndex(x => x.FullNameIndex);

        builder.HasOne(x => x.User)
            .WithOne(x => x.Student)
            .HasForeignKey<Student>(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Gender)
            .WithMany()
            .HasForeignKey(x => x.GenderId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Nationality)
            .WithMany()
            .HasForeignKey(x => x.NationalityId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Religion)
            .WithMany()
            .HasForeignKey(x => x.ReligionId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.StudentResidence)
            .WithMany()
            .HasForeignKey(x => x.StudentResidenceId)
            .OnDelete(DeleteBehavior.NoAction);

   
    }
}
