using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class SchoolConfiguration : IEntityTypeConfiguration<School>
{
    public void Configure(EntityTypeBuilder<School> builder)
    {
        builder.HasKey(x => x.Id);

        // Basic Information
        builder.Property(x => x.SchoolNumber)
            .HasMaxLength(50);

        builder.Property(x => x.SchoolName)
            .HasMaxLength(200);

        builder.Property(x => x.ShortName)
            .HasMaxLength(50);

        builder.Property(x => x.CommercialRegisterNumber)
            .HasMaxLength(50);

        builder.Property(x => x.NationalCompanyNumber)
            .HasMaxLength(50);

        builder.Property(x => x.TaxNumber)
            .HasMaxLength(50);

        builder.Property(x => x.CompanyNationality)
            .HasMaxLength(100);

        builder.Property(x => x.DateFormat)
            .HasMaxLength(50);

        builder.Property(x => x.MonthFormat)
            .HasMaxLength(50);

        builder.Property(x => x.SystemLanguage)
            .HasMaxLength(10);

        builder.Property(x => x.Logo)
            .HasMaxLength(500);

        builder.Property(x => x.LogoUrl)
            .HasMaxLength(500);

        // Address Information
        builder.Property(x => x.Country)
            .HasMaxLength(100);

        builder.Property(x => x.Region)
            .HasMaxLength(100);

        builder.Property(x => x.City)
            .HasMaxLength(100);

        builder.Property(x => x.District)
            .HasMaxLength(100);

        builder.Property(x => x.StreetName)
            .HasMaxLength(200);

        builder.Property(x => x.BuildingNumber)
            .HasMaxLength(50);

        builder.Property(x => x.PostalCode)
            .HasMaxLength(20);

        builder.Property(x => x.PoBox)
            .HasMaxLength(20);

        builder.Property(x => x.Phone)
            .HasMaxLength(20);

        builder.Property(x => x.Fax)
            .HasMaxLength(20);

        builder.Property(x => x.Website)
            .HasMaxLength(200);

        builder.Property(x => x.Email)
            .HasMaxLength(100);

        // Responsible Person Information
        builder.Property(x => x.ResponsibleName)
            .HasMaxLength(200);

        builder.Property(x => x.ResponsiblePhone)
            .HasMaxLength(20);

        builder.Property(x => x.ResponsibleEmail)
            .HasMaxLength(100);

        builder.Property(x => x.BranchNumber)
            .HasMaxLength(50);

        // Legacy fields
        builder.Property(x => x.NameEn)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.NameAr)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Address)
            .HasMaxLength(500);

        builder.HasMany(x => x.Grades)
            .WithOne(x => x.School)
            .HasForeignKey(x => x.SchoolId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}


