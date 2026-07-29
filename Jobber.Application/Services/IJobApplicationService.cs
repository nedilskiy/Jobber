using Jobber.Application.DTOs;
using Jobber.Application.Exceptions;
using Jobber.Application.Interfaces;
using Jobber.Domain.Entities;
using Jobber.Domain.Enums;

namespace Jobber.Application.Services;

public interface IJobApplicationService
{
    Task<JobApplicationDto> GetByIdAsync(Guid id, CancellationToken cT);
    Task<List<JobApplicationDto>> GetByCandidateIdAsync(Guid candidateId, CancellationToken cT);
    Task<List<JobApplicationDto>> GetByVacancyIdAsync(Guid vacancyId, Guid employerId, CancellationToken cT);
    Task<JobApplicationDto> CreateAsync(Guid candidateId, CreateJobApplicationRequest request, CancellationToken cT);

    Task<JobApplicationDto> UpdateStatusAsync(Guid applicationId, Guid employerId,
        UpdateJobApplicationStatusRequest request, CancellationToken cT);
}

public class JobApplicationService(IJobApplicationRepository jobRepository, IVacancyRepository vacancyRepository) : IJobApplicationService
{
    public async Task<JobApplicationDto> GetByIdAsync(Guid id, CancellationToken cT)
    {
        var application = await jobRepository.GetByIdAsync(id, cT)??
                          throw new NotFoundException($"JobApplication with id {id} not found.");
        
        return ToDto(application);
    }

    public async Task<List<JobApplicationDto>> GetByCandidateIdAsync(Guid candidateId, CancellationToken cT)
    {
        var applications = await jobRepository.GetByCandidateIdAsync(candidateId, cT);
        return applications.Select(ToDto).ToList();
    }

    public async Task<List<JobApplicationDto>> GetByVacancyIdAsync(Guid vacancyId, Guid employerId,
        CancellationToken cT)
    {
        var vacancy = await vacancyRepository.GetByIdAsync(vacancyId, cT)??
                      throw new NotFoundException($"Vacancy {vacancyId} not found.");

        if (vacancy.EmployerId != employerId)
            throw new ForbiddenException($"You will not see no-self vacancies");
        
        var applications = await jobRepository.GetByVacancyIdAsync(vacancyId, cT);
        return applications.Select(ToDto).ToList();
    }

    public async Task<JobApplicationDto> CreateAsync(Guid candidateId, CreateJobApplicationRequest request,
        CancellationToken cT)
    {
        var vacancy = await vacancyRepository.GetByIdAsync(request.VacancyId, cT)
                      ?? throw new NotFoundException($"Вакансия {request.VacancyId} не найдена");

        if (!vacancy.IsActive)
            throw new ValidationException("Вакансия закрыта, отклик невозможен");

        if (await jobRepository.ExistsAsync(candidateId, request.VacancyId, cT))
            throw new ValidationException("Вы уже откликались на эту вакансию");

        var application = new JobApplication
        {
            Id = Guid.NewGuid(),
            CoverLetter = request.CoverLetter,
            JobApplicationStatus = JobApplicationStatus.Pending,
            CandidateId = candidateId,
            VacancyId = request.VacancyId,
            CreatedAt = DateTime.UtcNow
        };

        await jobRepository.AddAsync(application, cT);
        return ToDto(application);
    }

    public async Task<JobApplicationDto> UpdateStatusAsync(Guid applicationId, Guid employerId,
        UpdateJobApplicationStatusRequest request,
        CancellationToken cT)
    {
        var application = await jobRepository.GetByIdAsync(applicationId, cT)
                          ?? throw new NotFoundException($"Отклик {applicationId} не найден");

        var vacancy = await vacancyRepository.GetByIdAsync(application.VacancyId, cT)
                      ?? throw new NotFoundException($"Вакансия {application.VacancyId} не найдена");

        if (vacancy.EmployerId != employerId)
            throw new ForbiddenException("Нельзя менять статус отклика на чужую вакансию");

        application.JobApplicationStatus = request.JobApplicationStatus;
        application.UpdatedAt = DateTime.UtcNow;

        await jobRepository.UpdateAsync(application, cT);
        return ToDto(application);
    }
    

    private static JobApplicationDto ToDto(JobApplication application) => new(
        application.Id,
        application.CoverLetter,
        application.JobApplicationStatus,
        application.CandidateId,
        application.VacancyId,
        application.CreatedAt);
}