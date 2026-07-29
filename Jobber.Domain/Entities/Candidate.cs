using Jobber.Domain.Enums;

namespace Jobber.Domain.Entities;

public class Candidate : BaseEntity
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    
    public ExperienceLevel ExperienceLevel { get; set; }
    public ICollection<JobApplication> Applications { get; set; }
}