using Jobber.Application.DTOs;
using Jobber.Application.Exceptions;
using Jobber.Application.Interfaces;
using Jobber.Domain.Entities;

namespace Jobber.Application.Services;

public interface ICandidateService
{
    Task<CandidateDto> GetByIdAsync(Guid id, CancellationToken cT);
    Task<CandidateDto> UpdateAsync(Guid candidateId, UpdateCandidateRequest request, CancellationToken cT);
}

public class CandidateService(ICandidateRepository candidateRepository) : ICandidateService
{
    public async Task<CandidateDto> GetByIdAsync(Guid id, CancellationToken cT)
    {
        var candidate = await candidateRepository.GetByIdAsync(id, cT) ??
                        throw new NotFoundException($"Candidate {id} not found");
        return ToDto(candidate);
    }

    public async Task<CandidateDto> UpdateAsync(Guid candidateId, UpdateCandidateRequest request, CancellationToken cT)
    {
        var candidate = await candidateRepository.GetByIdAsync(candidateId, cT) ??
                        throw new NotFoundException($"Candidate {candidateId} not found");
        
        candidate.Name = request.Name;
        candidate.Surname = request.Surname;
        candidate.ExperienceLevel = request.ExperienceLevel;
        candidate.UpdatedAt =  DateTime.UtcNow;
        
        await candidateRepository.UpdateAsync(candidate, cT);
        return ToDto(candidate);
    }

    private static CandidateDto ToDto(Candidate candidate) => new(
        candidate.Id,
        candidate.Name,
        candidate.Surname,
        candidate.Email,
        candidate.ExperienceLevel
    );
}