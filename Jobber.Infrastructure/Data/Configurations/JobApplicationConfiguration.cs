using Jobber.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jobber.Infrastructure.Data.Configurations;

public class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
{
    public void Configure(EntityTypeBuilder<JobApplication> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.CoverLetter)
            .HasMaxLength(2000);
        
        builder.HasIndex(x=> new {x.CandidateId, x.VacancyId}).IsUnique();
        
        builder.HasOne(x => x.Candidate)
            .WithMany(x => x.Applications)
            .HasForeignKey(x => x.CandidateId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(x => x.Vacancy)
            .WithMany(x => x.Applications)
            .HasForeignKey(x => x.VacancyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}