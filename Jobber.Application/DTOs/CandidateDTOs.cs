using Jobber.Domain.Enums;

namespace Jobber.Application.DTOs;

public record CandidateDto(
    Guid Id,
    string Name,
    string Surname,
    string Email,
    ExperienceLevel ExperienceLevel);

public record UpdateCandidateRequest(
    string Name,
    string Surname,
    ExperienceLevel ExperienceLevel);