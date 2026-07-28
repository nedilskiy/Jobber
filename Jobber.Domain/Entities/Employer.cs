namespace Jobber.Domain.Entities;

public class Employer : BaseEntity
{
    public string CompanyName { get; set; }
    public string Description { get; set; }
    public string Website { get; set; }
    
    public ICollection<Vacancy>  Vacancies { get; set; }
}