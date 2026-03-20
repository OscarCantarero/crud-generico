using EjercicioAcademiaCRUDGenerico.Domain.Entities;
using System.Linq.Expressions;

namespace EjercicioAcademiaCRUDGenerico.Infrastructure.Repositories;

public interface IRepository<T> where T : Entity
{
    Task<T?> GetByIdAsync(int id, string[]? navigationProperties = null);
    Task<IEnumerable<T>> GetAllAsync(string[]? navigationProperties = null, int? skip = null, int? take = null);
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, string[]? navigationProperties = null);
    Task<int> CountAsync();
    Task<int> CountAsync(Expression<Func<T, bool>> predicate);
    Task<T> AddAsync(T entity);
    Task AddRangeAsync(IEnumerable<T> entities);
    Task<T> UpdateAsync(T entity, byte[]? originalRowVersion = null);
    Task DeleteAsync(T entity);
    Task DeleteByIdAsync(int id);
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
    IQueryable<T> GetQueryable(string[]? navigationProperties = null);
}
