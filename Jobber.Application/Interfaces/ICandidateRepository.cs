using Jobber.Domain.Entities;

namespace Jobber.Application.Interfaces;

public interface ICandidateRepository : IRepository<Candidate>
{
    Task<Candidate?> GetByEmailAsync(string email, CancellationToken cT);
}