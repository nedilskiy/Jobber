namespace Jobber.Application.DTOs;

public record EmployerDto(
    Guid Id,
    string CompanyName,
    string Description,
    string Website );

public record UpdateEmployerRequest(
    string CompanyName,
    string Description,
    string Website );