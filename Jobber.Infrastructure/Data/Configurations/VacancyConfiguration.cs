using Jobber.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jobber.Infrastructure.Data.Configurations;

public class VacancyConfiguration : IEntityTypeConfiguration<Vacancy>
{
    public void Configure(EntityTypeBuilder<Vacancy> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(x=>x.Description)
            .IsRequired()
            .HasMaxLength(4000);
        
        builder.HasOne(x=>x.Employer)
            .WithMany(x=>x.Vacancies)
            .HasForeignKey(x=>x.EmployerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.ExperienceLevel);
        builder.HasIndex(x => x.IsActive);
    }
}