using Jobber.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jobber.Infrastructure.Data.Configurations;

public class EmployerConfiguration : IEntityTypeConfiguration<Employer>
{
    public void Configure(EntityTypeBuilder<Employer> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x=> x.CompanyName)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(x=>x.Description)
            .IsRequired()
            .HasMaxLength(4000);
        builder.Property(x => x.Website)
            .HasMaxLength(100);
    }
}