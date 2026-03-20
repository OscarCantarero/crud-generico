using EjercicioAcademiaCRUDGenerico.Application.DTOs;
using EjercicioAcademiaCRUDGenerico.Application.Services;
using EjercicioAcademiaCRUDGenerico.Domain.Entities;
using EjercicioAcademiaCRUDGenerico.Shared.Exceptions;
using EjercicioAcademiaCRUDGenerico.Shared.Extensions;
using EjercicioAcademiaCRUDGenerico.Shared.Results;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace EjercicioAcademiaCRUDGenerico.Presentation.Controllers;

/// <summary>
/// Controlador CRUD genérico para entidades dinámicas.
/// </summary>
/// <remarks>
/// Endpoint base: <c>/api/entity/{entityName}</c>.
/// Soporta operaciones REST para cualquier entidad registrada en el dominio.
/// </remarks>
[ApiController]
[Route("api/entity/{entityName}")]
[Produces("application/json")]
public class GenericEntityController : ControllerBase
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IDtoValidatorFactory _validatorFactory;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public GenericEntityController(IServiceProvider serviceProvider, IDtoValidatorFactory validatorFactory)
    {
        _serviceProvider = serviceProvider;
        _validatorFactory = validatorFactory;
    }

    /// <summary>
    /// Obtiene todos los registros de la entidad indicada.
    /// </summary>
    /// <param name="entityName">Nombre de la entidad (ejemplo: Categoria, Sucursal, Producto).</param>
    /// <param name="skip">Cantidad de registros a omitir.</param>
    /// <param name="take">Cantidad máxima de registros a retornar.</param>
    /// <param name="fields">Campos opcionales separados por coma para filtrar la respuesta (ej: Nombre,Activo).</param>
    /// <returns>Listado de registros de la entidad.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(EntityListResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(object), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EntityListResponseDto>> GetAll(string entityName, [FromQuery] int? skip = null, [FromQuery] int? take = null, [FromQuery] string? fields = null)
    {
        try
        {
            var service = ResolveService(entityName, out var serviceType);
            var method = serviceType.GetMethod("GetAllAsync", new[] { typeof(int?), typeof(int?) });
            var result = await (dynamic)method!.Invoke(service, new object?[] { skip, take })!;

            if (!result.IsSuccess)
                return MapFailure(result.ErrorCode, result.ErrorMessage);

            IEnumerable<EntityResponseDto> data = result.Value;
            var requestedFields = ParseFields(fields);
            var filteredData = FilterResponseFields(data, requestedFields).ToList();

            return Ok(new EntityListResponseDto
            {
                Count = filteredData.Count,
                Data = filteredData
            });
        }
        catch (InvalidEntityException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Obtiene un registro específico por ID.
    /// </summary>
    /// <param name="entityName">Nombre de la entidad.</param>
    /// <param name="id">ID del registro.</param>
    /// <param name="fields">Campos opcionales separados por coma para filtrar la respuesta (ej: Nombre,Activo).</param>
    /// <returns>Registro encontrado.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EntityResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EntityResponseDto>> GetById(string entityName, int id, [FromQuery] string? fields = null)
    {
        try
        {
            var service = ResolveService(entityName, out var serviceType);
            var method = serviceType.GetMethod("GetByIdAsync", new[] { typeof(int) });
            var result = await (dynamic)method!.Invoke(service, new object[] { id })!;

            if (!result.IsSuccess)
                return MapFailure(result.ErrorCode, result.ErrorMessage);

            var dto = (EntityResponseDto)result.Value;
            var requestedFields = ParseFields(fields);
            return Ok(FilterSingleResponseFields(dto, requestedFields));
        }
        catch (InvalidEntityException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Crea un nuevo registro para la entidad indicada.
    /// </summary>
    /// <param name="entityName">Nombre de la entidad.</param>
    /// <param name="dto">Body JSON con datos de creación.</param>
    /// <returns>Registro creado.</returns>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(EntityResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(object), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EntityResponseDto>> Create(string entityName, [FromBody] object? dto)
    {
        try
        {
            var createDtoType = EntityReflectionHelper.GetCreateDtoType(entityName);
            if (createDtoType == null)
                return BadRequest(new { message = $"No se encontró DTO de creación para {entityName}" });

            if (dto == null)
                return BadRequest(new { message = "Body requerido" });

            var dtoInstance = ConvertToDto(dto, createDtoType);
            var validation = await ValidateDtoAsync(createDtoType, dtoInstance);
            if (validation != null)
                return BadRequest(validation);

            var service = ResolveService(entityName, out var serviceType);
            var method = serviceType.GetMethod("CreateAsync", new[] { typeof(object) });
            var result = await (dynamic)method!.Invoke(service, new[] { dtoInstance })!;

            if (!result.IsSuccess)
                return MapFailure(result.ErrorCode, result.ErrorMessage);

            EntityResponseDto value = result.Value;
            return CreatedAtAction(nameof(GetById), new { entityName, id = value.Id }, value);
        }
        catch (InvalidEntityException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Actualiza un registro existente de la entidad indicada.
    /// Si no se envían todas las propiedades, se conservan los valores actuales no enviados.
    /// </summary>
    /// <param name="entityName">Nombre de la entidad.</param>
    /// <param name="id">ID del registro a actualizar.</param>
    /// <param name="dto">Body JSON con datos de actualización (parcial o completo).</param>
    /// <returns>Registro actualizado.</returns>
    [HttpPut("{id:int}")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(EntityResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(object), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EntityResponseDto>> Update(string entityName, int id, [FromBody] object? dto)
    {
        try
        {
            var updateDtoType = EntityReflectionHelper.GetUpdateDtoType(entityName);
            if (updateDtoType == null)
                return BadRequest(new { message = $"No se encontró DTO de actualización para {entityName}" });

            if (dto == null)
                return BadRequest(new { message = "Body requerido" });

            var unknownProperties = GetUnknownProperties(dto, updateDtoType, ["id"]);
            if (unknownProperties.Count > 0)
            {
                return BadRequest(new
                {
                    message = "El payload contiene propiedades no soportadas para esta entidad.",
                    unknownProperties
                });
            }

            var service = ResolveService(entityName, out var serviceType);

            // Obtener el estado actual para merge de propiedades no enviadas
            var getMethod = serviceType.GetMethod("GetByIdAsync", new[] { typeof(int) });
            var currentResult = await (dynamic)getMethod!.Invoke(service, new object[] { id })!;

            if (!currentResult.IsSuccess)
                return MapFailure(currentResult.ErrorCode, currentResult.ErrorMessage);

            EntityResponseDto current = currentResult.Value;
            var dtoInstance = BuildMergedUpdateDto(updateDtoType, id, dto, current);

            var validation = await ValidateDtoAsync(updateDtoType, dtoInstance);
            if (validation != null)
                return BadRequest(validation);

            var method = serviceType.GetMethod("UpdateAsync", new[] { typeof(object) });
            var result = await (dynamic)method!.Invoke(service, new[] { dtoInstance })!;

            if (!result.IsSuccess)
                return MapFailure(result.ErrorCode, result.ErrorMessage);

            return Ok((EntityResponseDto)result.Value);
        }
        catch (InvalidEntityException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Elimina lógicamente un registro (soft delete).
    /// </summary>
    /// <param name="entityName">Nombre de la entidad.</param>
    /// <param name="id">ID del registro a eliminar.</param>
    /// <returns>Sin contenido si la eliminación fue exitosa.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(object), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(string entityName, int id)
    {
        try
        {
            var service = ResolveService(entityName, out var serviceType);
            var method = serviceType.GetMethod("DeleteAsync", new[] { typeof(int) });
            var result = await (dynamic)method!.Invoke(service, new object[] { id })!;

            if (!result.IsSuccess)
                return MapFailure(result.ErrorCode, result.ErrorMessage);

            return NoContent();
        }
        catch (InvalidEntityException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private object ResolveService(string entityName, out Type serviceType)
    {
        var entityType = GetEntityType(entityName);
        serviceType = typeof(IEntityService<>).MakeGenericType(entityType);
        return _serviceProvider.GetService(serviceType)
               ?? throw new InvalidEntityException($"No hay servicio registrado para {entityName}");
    }

    private Type GetEntityType(string entityName)
    {
        var entities = EntityReflectionHelper.GetAllEntities();
        if (!entities.TryGetValue(entityName, out var entityType))
            throw new InvalidEntityException($"Entidad '{entityName}' no encontrada. Entidades disponibles: {string.Join(", ", entities.Keys)}");

        return entityType;
    }

    private async Task<object?> ValidateDtoAsync(Type dtoType, object dtoInstance)
    {
        var validator = _validatorFactory.GetValidator(dtoType);
        if (validator == null)
            return null;

        var context = new ValidationContext<object>(dtoInstance);
        var validationResult = await validator.ValidateAsync(context);
        if (validationResult.IsValid)
            return null;

        var errors = validationResult.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

        return new { message = "Errores de validación encontrados", errors };
    }

    private ActionResult MapFailure(string? errorCode, string? errorMessage)
    {
        return errorCode switch
        {
            "NotFound" => NotFound(new { message = errorMessage }),
            "Validation" => BadRequest(new { message = errorMessage }),
            "ConcurrencyConflict" => Conflict(new { message = errorMessage }),
            _ => StatusCode(500, new { message = "Error interno del servidor", details = errorMessage })
        };
    }

    private object ConvertToDto(object source, Type targetDtoType)
    {
        var json = JsonSerializer.Serialize(source);
        var instance = JsonSerializer.Deserialize(json, targetDtoType, JsonOptions);
        return instance ?? throw new InvalidEntityException("No se pudo deserializar el DTO");
    }

    private object BuildMergedUpdateDto(Type updateDtoType, int id, object incomingDto, EntityResponseDto current)
    {
        var mergedNode = JsonSerializer.SerializeToNode(current.Data, JsonOptions) as JsonObject ?? new JsonObject();
        mergedNode["id"] = id;

        var incomingNode = JsonSerializer.SerializeToNode(incomingDto, JsonOptions) as JsonObject;
        if (incomingNode != null)
        {
            foreach (var prop in incomingNode)
            {
                mergedNode[prop.Key] = prop.Value?.DeepClone();
            }
        }

        var instance = JsonSerializer.Deserialize(mergedNode.ToJsonString(), updateDtoType, JsonOptions);
        return instance ?? throw new InvalidEntityException("No se pudo construir DTO de actualización");
    }

    private static List<string> GetUnknownProperties(object incomingDto, Type targetDtoType, IEnumerable<string>? allowedExtras = null)
    {
        var incomingNode = JsonSerializer.SerializeToNode(incomingDto) as JsonObject;
        if (incomingNode == null)
            return [];

        var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var prop in targetDtoType.GetProperties())
            allowed.Add(prop.Name);

        if (allowedExtras != null)
        {
            foreach (var extra in allowedExtras)
                allowed.Add(extra);
        }

        var unknown = new List<string>();
        foreach (var incoming in incomingNode)
        {
            if (!allowed.Contains(incoming.Key))
                unknown.Add(incoming.Key);
        }

        return unknown;
    }

    private static HashSet<string>? ParseFields(string? fields)
    {
        if (string.IsNullOrWhiteSpace(fields))
            return null;

        var values = fields
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return values.Count == 0 ? null : values;
    }

    private static IEnumerable<EntityResponseDto> FilterResponseFields(IEnumerable<EntityResponseDto> source, HashSet<string>? fields)
    {
        foreach (var item in source)
        {
            yield return FilterSingleResponseFields(item, fields);
        }
    }

    private static EntityResponseDto FilterSingleResponseFields(EntityResponseDto source, HashSet<string>? fields)
    {
        Dictionary<string, object?> filtered;

        if (fields == null)
        {
            filtered = source.Data
                .Where(kv => !IsTechnicalField(kv.Key))
                .ToDictionary(kv => kv.Key, kv => kv.Value);
        }
        else
        {
            filtered = source.Data
                .Where(kv => fields.Contains(kv.Key))
                .ToDictionary(kv => kv.Key, kv => kv.Value);
        }

        return new EntityResponseDto
        {
            Id = source.Id,
            CreatedAt = source.CreatedAt,
            UpdatedAt = source.UpdatedAt,
            Data = filtered
        };
    }

    private static bool IsTechnicalField(string key)
    {
        return key.Equals("RowVersion", StringComparison.OrdinalIgnoreCase);
    }
}
