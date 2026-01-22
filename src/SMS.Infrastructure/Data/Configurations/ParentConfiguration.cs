using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class ParentConfiguration : IEntityTypeConfiguration<Parent>
{
    public void Configure(EntityTypeBuilder<Parent> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(x => x.ParentNumber)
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

        builder.Property(x => x.Address)
            .HasMaxLength(500);

        builder.Property(x => x.PhotoUrl)
            .HasMaxLength(500);

        builder.HasIndex(x => x.NationalId)
            .IsUnique();

        builder.HasIndex(x => x.ParentNumber)
            .IsUnique();

        builder.HasIndex(x => x.FullNameIndex);

        builder.HasOne(x => x.User)
            .WithOne(x => x.Parent)
            .HasForeignKey<Parent>(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Gender)
            .WithMany()
            .HasForeignKey(x => x.GenderId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Nationality)
            .WithMany()
            .HasForeignKey(x => x.NationalityId)
            .OnDelete(DeleteBehavior.NoAction);

    }
}
