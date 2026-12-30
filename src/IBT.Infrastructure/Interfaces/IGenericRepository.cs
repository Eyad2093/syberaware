using IBT.Domain.Entities;

namespace IBT.Infrastructure.Interfaces;

public interface IGenericRepository<T> where T : BaseEntity
{
    Task <T> GetByIdAsync(Guid id);
    Task <IEnumerable<T>> GetAllAsync();
    Task <T> CreateAsync(T entity);
    Task <T> UpdateAsync(T entity);
    Task <IEnumerable<T>> GetDeletedAsync();
    Task RestoreAsync(Guid id);
    Task <int> GetCountAsync();

}