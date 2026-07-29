using Jobber.Domain.Enums;

namespace Jobber.Application.DTOs;

public record JobApplicationDto(
    Guid Id,
    string CoverLetter,
    JobApplicationStatus JobApplicationStatus,
    Guid CandidateId,
    Guid VacancyId,
    DateTime CreatedAt );

public record CreateJobApplicationRequest(
    Guid VacancyId,
    string CoverLetter );

public record UpdateJobApplicationStatusRequest(
    JobApplicationStatus JobApplicationStatus );