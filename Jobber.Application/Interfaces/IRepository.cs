using Jobber.Domain.Entities;

namespace Jobber.Application.Interfaces;

public interface IRepository<T> where T : BaseEntity
{ 
    Task<T?> GetByIdAsync(Guid id, CancellationToken cT);
    Task<List<T>> GetAllAsync(CancellationToken cT);
    Task AddAsync(T entity, CancellationToken cT);
    Task UpdateAsync(T entity, CancellationToken cT);
    Task DeleteAsync(T entity, CancellationToken cT);
}