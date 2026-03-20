using EjercicioAcademiaCRUDGenerico.Application.DTOs;
using EjercicioAcademiaCRUDGenerico.Domain.Entities;
using EjercicioAcademiaCRUDGenerico.Shared.Results;
using System.Linq.Expressions;

namespace EjercicioAcademiaCRUDGenerico.Application.Services;

public interface IEntityService<T> where T : Entity
{
    Task<Result<EntityResponseDto>> GetByIdAsync(int id);
    Task<Result<IEnumerable<EntityResponseDto>>> GetAllAsync(int? skip = null, int? take = null);
    Task<Result<IEnumerable<EntityResponseDto>>> FindAsync(Expression<Func<T, bool>> predicate);
    Task<Result<int>> CountAsync();
    Task<Result<EntityResponseDto>> CreateAsync(object createDto);
    Task<Result<EntityResponseDto>> UpdateAsync(object updateDto);
    Task<Result> DeleteAsync(int id);
}
