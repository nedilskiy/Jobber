using Jobber.Domain.Enums;

namespace Jobber.Domain.Entities;

public class Vacancy : BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public ExperienceLevel ExperienceLevel { get; set; }
    public EmploymentType EmploymentType { get; set; }
    public WorkFormat WorkFormat { get; set; }
    public int SalaryFrom { get; set; }
    public int SalaryTo { get; set; }
    public bool IsActive { get; set; }
    
    public Guid EmployerId { get; set; }
    public Employer Employer { get; set; }
    public ICollection<JobApplication> Applications { get; set; }
}