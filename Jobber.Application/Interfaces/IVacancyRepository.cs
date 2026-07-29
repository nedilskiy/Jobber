using Jobber.Domain.Entities;
using Jobber.Domain.Enums;

namespace Jobber.Application.Interfaces;

public interface IVacancyRepository : IRepository<Vacancy>
{
    Task<List<Vacancy>> GetActiveAsync(CancellationToken cT);
    Task<List<Vacancy>> GetByEmployerIdAsync(Guid employerId, CancellationToken cT);

    Task<List<Vacancy>> SearchAsync(
        string? title,
        ExperienceLevel? experienceLevel,
        EmploymentType? employmentType,
        WorkFormat? workFormat,
        CancellationToken cT);
}