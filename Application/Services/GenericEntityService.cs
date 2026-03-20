using AutoMapper;
using EjercicioAcademiaCRUDGenerico.Application.DTOs;
using EjercicioAcademiaCRUDGenerico.Domain.Entities;
using EjercicioAcademiaCRUDGenerico.Infrastructure.Repositories;
using EjercicioAcademiaCRUDGenerico.Shared.Results;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EjercicioAcademiaCRUDGenerico.Application.Services;

public class GenericEntityService<T> : IEntityService<T> where T : Entity
{
    private readonly IRepository<T> _repository;
    private readonly IMapper _mapper;

    public GenericEntityService(IRepository<T> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<EntityResponseDto>> GetByIdAsync(int id)
    {
        try
        {
            var entity = await _repository.GetByIdAsync(id, GetNavigationProperties());
            if (entity == null)
                return Result<EntityResponseDto>.Failure("NotFound", $"{typeof(T).Name} con ID {id} no encontrado");

            var dto = _mapper.Map<EntityResponseDto>(entity);
            return Result<EntityResponseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<EntityResponseDto>.Failure("InternalError", ex.Message);
        }
    }

    public async Task<Result<IEnumerable<EntityResponseDto>>> GetAllAsync(int? skip = null, int? take = null)
    {
        try
        {
            var entities = await _repository.GetAllAsync(GetNavigationProperties(), skip, take);
            var dtos = _mapper.Map<IEnumerable<EntityResponseDto>>(entities);
            return Result<IEnumerable<EntityResponseDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<EntityResponseDto>>.Failure("InternalError", ex.Message);
        }
    }

    public async Task<Result<IEnumerable<EntityResponseDto>>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        try
        {
            var entities = await _repository.FindAsync(predicate, GetNavigationProperties());
            var dtos = _mapper.Map<IEnumerable<EntityResponseDto>>(entities);
            return Result<IEnumerable<EntityResponseDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<EntityResponseDto>>.Failure("InternalError", ex.Message);
        }
    }

    public async Task<Result<int>> CountAsync()
    {
        try
        {
            var count = await _repository.CountAsync();
            return Result<int>.Success(count);
        }
        catch (Exception ex)
        {
            return Result<int>.Failure("InternalError", ex.Message);
        }
    }

    public async Task<Result<EntityResponseDto>> CreateAsync(object createDto)
    {
        try
        {
            var entity = _mapper.Map<T>(createDto);
            var created = await _repository.AddAsync(entity);
            var dto = _mapper.Map<EntityResponseDto>(created);
            return Result<EntityResponseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<EntityResponseDto>.Failure("InternalError", ex.Message);
        }
    }

    public async Task<Result<EntityResponseDto>> UpdateAsync(object updateDto)
    {
        try
        {
            var dtoEntity = _mapper.Map<T>(updateDto);
            var existing = await _repository.GetByIdAsync(dtoEntity.Id, GetNavigationProperties());
            if (existing == null)
                return Result<EntityResponseDto>.Failure("NotFound", $"{typeof(T).Name} con ID {dtoEntity.Id} no encontrado");

            _mapper.Map(updateDto, existing);
            existing.UpdatedAt = DateTime.UtcNow;

            var originalRowVersion = dtoEntity.RowVersion is { Length: > 0 } ? dtoEntity.RowVersion : null;
            var updated = await _repository.UpdateAsync(existing, originalRowVersion);

            var dto = _mapper.Map<EntityResponseDto>(updated);
            return Result<EntityResponseDto>.Success(dto);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result<EntityResponseDto>.Failure("ConcurrencyConflict", "El registro fue modificado por otro proceso. Recarga y vuelve a intentar.");
        }
        catch (Exception ex)
        {
            return Result<EntityResponseDto>.Failure("InternalError", ex.Message);
        }
    }

    public async Task<Result> DeleteAsync(int id)
    {
        try
        {
            var existing = await _repository.GetByIdAsync(id, GetNavigationProperties());
            if (existing == null)
                return Result.Failure("NotFound", $"{typeof(T).Name} con ID {id} no encontrado");

            await _repository.DeleteAsync(existing);
            return Result.Success();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure("ConcurrencyConflict", "El registro fue modificado por otro proceso. Recarga y vuelve a intentar.");
        }
        catch (Exception ex)
        {
            return Result.Failure("InternalError", ex.Message);
        }
    }

    private string[]? GetNavigationProperties()
    {
        var properties = typeof(T).GetProperties();
        var navigationProps = new List<string>();

        foreach (var prop in properties)
        {
            if (prop.GetGetMethod()?.IsVirtual == true &&
                typeof(Entity).IsAssignableFrom(prop.PropertyType))
            {
                navigationProps.Add(prop.Name);
            }
        }

        return navigationProps.Count > 0 ? navigationProps.ToArray() : null;
    }
}
