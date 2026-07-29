using Jobber.Domain.Entities;

namespace Jobber.Application.Interfaces;

public interface IJobApplicationRepository : IRepository<JobApplication>
{
    Task<List<JobApplication>> GetByCandidateIdAsync(Guid candidateId, CancellationToken cT);
    Task<List<JobApplication>> GetByVacancyIdAsync(Guid vacancyId, CancellationToken cT);
    Task<bool> ExistsAsync(Guid candidateId, Guid vacancyId, CancellationToken cT);
}