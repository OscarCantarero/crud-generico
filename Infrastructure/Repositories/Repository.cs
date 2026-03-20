using EjercicioAcademiaCRUDGenerico.Domain.Entities;
using EjercicioAcademiaCRUDGenerico.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EjercicioAcademiaCRUDGenerico.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : Entity
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(int id, string[]? navigationProperties = null)
    {
        var query = GetQueryable(navigationProperties);
        return await query.FirstOrDefaultAsync(e => e.Id == id);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync(string[]? navigationProperties = null, int? skip = null, int? take = null)
    {
        var query = GetQueryable(navigationProperties);

        if (skip.HasValue)
            query = query.Skip(skip.Value);

        if (take.HasValue)
            query = query.Take(take.Value);

        return await query.ToListAsync();
    }

    public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, string[]? navigationProperties = null)
    {
        var query = GetQueryable(navigationProperties);
        return await query.Where(predicate).ToListAsync();
    }

    public virtual async Task<int> CountAsync()
    {
        return await _dbSet.Where(e => !e.IsDeleted).CountAsync();
    }

    public virtual async Task<int> CountAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(e => !e.IsDeleted).Where(predicate).CountAsync();
    }

    public virtual async Task<T> AddAsync(T entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.IsDeleted = false;

        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();

        return entity;
    }

    public virtual async Task AddRangeAsync(IEnumerable<T> entities)
    {
        var enumerable = entities.ToList();
        foreach (var entity in enumerable)
        {
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.IsDeleted = false;
        }

        await _dbSet.AddRangeAsync(enumerable);
        await _context.SaveChangesAsync();
    }

    public virtual async Task<T> UpdateAsync(T entity, byte[]? originalRowVersion = null)
    {
        entity.UpdatedAt = DateTime.UtcNow;

        var entry = _context.Entry(entity);
        if (originalRowVersion is { Length: > 0 })
        {
            entry.Property(e => e.RowVersion).OriginalValue = originalRowVersion;
        }

        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public virtual async Task DeleteAsync(T entity)
    {
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task DeleteByIdAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            await DeleteAsync(entity);
        }
    }

    public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(e => !e.IsDeleted).AnyAsync(predicate);
    }

    public virtual IQueryable<T> GetQueryable(string[]? navigationProperties = null)
    {
        IQueryable<T> query = _dbSet.Where(e => !e.IsDeleted);

        if (navigationProperties?.Length > 0)
        {
            foreach (var property in navigationProperties)
            {
                try
                {
                    query = query.Include(property);
                }
                catch { }
            }
        }

        return query;
    }
}
