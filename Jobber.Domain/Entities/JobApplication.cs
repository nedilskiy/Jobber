using Jobber.Domain.Enums;

namespace Jobber.Domain.Entities;

public class JobApplication : BaseEntity
{
    public string CoverLetter { get; set; }
    public JobApplicationStatus JobApplicationStatus { get; set; }
    
    public Guid CandidateId { get; set; }
    public Candidate Candidate { get; set; }
    
    public Guid VacancyId { get; set; }
    public Vacancy Vacancy { get; set; }
}
