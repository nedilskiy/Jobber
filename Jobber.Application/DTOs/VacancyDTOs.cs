using Jobber.Domain.Enums;

namespace Jobber.Application.DTOs;

public record VacancyDto(
    Guid Id,
    string Title,
    string Description,
    ExperienceLevel ExperienceLevel,
    EmploymentType EmploymentType,
    WorkFormat WorkFormat,
    int SalaryFrom,
    int SalaryTo,
    bool IsActive,
    Guid EmployerId,
    DateTime CreatedAt );

public record CreateVacancyRequest(
    string Title,
    string Description,
    ExperienceLevel ExperienceLevel,
    EmploymentType EmploymentType,
    WorkFormat WorkFormat,
    int SalaryFrom,
    int SalaryTo,
    bool IsActive );

public record UpdateVacancyRequest(
    string Title,
    string Description,
    ExperienceLevel ExperienceLevel,
    EmploymentType EmploymentType,
    WorkFormat WorkFormat,
    int SalaryFrom,
    int SalaryTo,
    bool IsActive );