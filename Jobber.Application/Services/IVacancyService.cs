using Jobber.Application.DTOs;
using Jobber.Application.Exceptions;
using Jobber.Application.Interfaces;
using Jobber.Domain.Entities;
using Jobber.Domain.Enums;

namespace Jobber.Application.Services;

public interface IVacancyService
{
    Task<VacancyDto> GetByIdAsync(Guid vacancyId, CancellationToken cT);
    Task<List<VacancyDto>> GetActiveAsync(CancellationToken cT);
    Task<List<VacancyDto>> GetByEmployerIdAsync(Guid employerId, CancellationToken cT);

    Task<List<VacancyDto>> SearchAsync(
        string? title,
        ExperienceLevel? experienceLevel,
        EmploymentType? employmentType,
        WorkFormat? workFormat,
        CancellationToken cT);

    Task<VacancyDto> CreateAsync(Guid employerId, CreateVacancyRequest request, CancellationToken cT);
    Task<VacancyDto> UpdateAsync(Guid vacancyId, Guid employerId, UpdateVacancyRequest request, CancellationToken cT);
    Task DeleteAsync(Guid vacancyId, Guid employerId, CancellationToken cT);

    public class VacancyService(IVacancyRepository vacancyRepository) : IVacancyService
    {
        public async Task<VacancyDto> GetByIdAsync(Guid vacancyId, CancellationToken cT)
        {
            var vacancy = await vacancyRepository.GetByIdAsync(vacancyId, cT) ??
                          throw new NotFoundException($"Vacancy {vacancyId} not found");
            return ToDto(vacancy);
        }

        public async Task<List<VacancyDto>> GetActiveAsync(CancellationToken cT)
        {
            var vacancies = await vacancyRepository.GetActiveAsync(cT);
            return vacancies.Select(ToDto).ToList();
        }

        public async Task<List<VacancyDto>> GetByEmployerIdAsync(Guid employerId, CancellationToken cT)
        {   
            var vacancies = await vacancyRepository.GetByEmployerIdAsync(employerId, cT);
            return vacancies.Select(ToDto).ToList();
        }

        public async Task<List<VacancyDto>> SearchAsync(string? title, ExperienceLevel? experienceLevel,
            EmploymentType? employmentType,
            WorkFormat? workFormat, CancellationToken cT)
        {
            var vacancies = await vacancyRepository.SearchAsync(title, experienceLevel, employmentType, workFormat, cT);
            return vacancies.Select(ToDto).ToList();
        }

        public async Task<VacancyDto> CreateAsync(Guid employerId, CreateVacancyRequest request, CancellationToken cT)
        {
            var vacancy = new Vacancy
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                ExperienceLevel = request.ExperienceLevel,
                EmploymentType = request.EmploymentType,
                WorkFormat = request.WorkFormat,
                SalaryFrom = request.SalaryFrom,
                SalaryTo = request.SalaryTo,
                IsActive = true,
                EmployerId = employerId,
                CreatedAt = DateTime.UtcNow
            };
            
            await vacancyRepository.AddAsync(vacancy, cT);
            return ToDto(vacancy);
        }

        public async Task<VacancyDto> UpdateAsync(Guid vacancyId, Guid employerId, UpdateVacancyRequest request,
            CancellationToken cT)
        {
            var vacancy = await vacancyRepository.GetByIdAsync(vacancyId, cT) ?? throw new NotFoundException($"Vacancy {vacancyId} not found");

            if (vacancy.EmployerId != employerId)
                throw new ForbiddenException("Not will update no-self vacancy");

            vacancy.Title = request.Title;
            vacancy.Description = request.Description;
            vacancy.ExperienceLevel = request.ExperienceLevel;
            vacancy.EmploymentType = request.EmploymentType;
            vacancy.WorkFormat = request.WorkFormat;
            vacancy.SalaryFrom = request.SalaryFrom;
            vacancy.SalaryTo = request.SalaryTo;
            vacancy.IsActive = request.IsActive;
            vacancy.UpdatedAt = DateTime.UtcNow;
            
            await vacancyRepository.UpdateAsync(vacancy, cT);
            return ToDto(vacancy);
        }

        public async Task DeleteAsync(Guid vacancyId, Guid employerId, CancellationToken cT)
        {
            var vacancy = await vacancyRepository.GetByIdAsync(vacancyId, cT) ??
                          throw new NotFoundException($"Vacancy {vacancyId} not found");
            
            if(vacancy.EmployerId != employerId)
                throw new ForbiddenException("Not will delete no-self vacancy");

            await vacancyRepository.DeleteAsync(vacancy, cT);
        }

        private static VacancyDto ToDto(Vacancy vacancy) => new(
            vacancy.Id,
            vacancy.Title,
            vacancy.Description,
            vacancy.ExperienceLevel,
            vacancy.EmploymentType,
            vacancy.WorkFormat,
            vacancy.SalaryFrom,
            vacancy.SalaryTo,
            vacancy.IsActive,
            vacancy.EmployerId,
            vacancy.CreatedAt);
    }
}