using Jobber.Application.DTOs;
using Jobber.Application.Exceptions;
using Jobber.Application.Interfaces;
using Jobber.Domain.Entities;

namespace Jobber.Application.Services;

public interface IEmployerService
{
    Task<EmployerDto> GetByIdAsync(Guid id, CancellationToken cT);
    Task<EmployerDto> UpdateAsync(Guid employerId, UpdateEmployerRequest request, CancellationToken cT);
}

public class EmployerService(IEmployerRepository employerRepository) : IEmployerService
{
    public async Task<EmployerDto> GetByIdAsync(Guid id, CancellationToken cT)
    {
        var employer = await employerRepository.GetByIdAsync(id, cT) ??
                       throw new NotFoundException($"The employer with id {id} not found.");

        return ToDto(employer);
    }

    public async Task<EmployerDto> UpdateAsync(Guid employerId, UpdateEmployerRequest request, CancellationToken cT)
    {
        var employer = await  employerRepository.GetByIdAsync(employerId, cT) ??
                       throw new NotFoundException($"The employer with id {employerId} not found.");

        employer.CompanyName = request.CompanyName;
        employer.Description = request.Description;
        employer.Website = request.Website;
        employer.UpdatedAt =  DateTime.UtcNow;
        await employerRepository.UpdateAsync(employer, cT);
        return ToDto(employer);
    }

    private static EmployerDto ToDto(Employer employer) => new(
        employer.Id,
        employer.CompanyName,
        employer.Description,
        employer.Website);
}