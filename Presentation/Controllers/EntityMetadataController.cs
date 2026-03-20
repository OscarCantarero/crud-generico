using EjercicioAcademiaCRUDGenerico.Application.DTOs.Metadata;
using EjercicioAcademiaCRUDGenerico.Domain.Entities;
using EjercicioAcademiaCRUDGenerico.Shared.Extensions;
using Microsoft.AspNetCore.Mvc;
using System.Collections;
using System.Reflection;
using System.Text.Json;

namespace EjercicioAcademiaCRUDGenerico.Presentation.Controllers;

/// <summary>
/// Endpoint de metadata para descubrir entidades y estructura de campos del CRUD genérico.
/// </summary>
[ApiController]
[Route("api/entity/metadata")]
[Produces("application/json")]
public class EntityMetadataController : ControllerBase
{
    /// <summary>
    /// Lista las entidades disponibles en el endpoint genérico.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EntityMetadataSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public ActionResult<IEnumerable<EntityMetadataSummaryDto>> GetEntities()
    {
        var entities = EntityReflectionHelper.GetAllEntities()
            .Values
            .OrderBy(e => e.Name)
            .Select(entityType => new EntityMetadataSummaryDto
            {
                EntityName = entityType.Name,
                Endpoint = $"/api/entity/{entityType.Name}",
                HasCreateDto = EntityReflectionHelper.GetCreateDtoType(entityType.Name) != null,
                HasUpdateDto = EntityReflectionHelper.GetUpdateDtoType(entityType.Name) != null
            })
            .ToList();

        return Ok(entities);
    }

    /// <summary>
    /// Obtiene metadata detallada de una entidad específica.
    /// </summary>
    /// <param name="entityName">Nombre de la entidad (ej: Categoria, Sucursal, Producto).</param>
    [HttpGet("{entityName}")]
    [ProducesResponseType(typeof(EntityMetadataDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MetadataNotFoundDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public ActionResult<EntityMetadataDetailDto> GetEntityMetadata(string entityName)
    {
        var entities = EntityReflectionHelper.GetAllEntities();
        if (!entities.TryGetValue(entityName, out var entityType))
        {
            return NotFound(new MetadataNotFoundDto
            {
                Message = $"Entidad '{entityName}' no encontrada.",
                AvailableEntities = entities.Keys.OrderBy(x => x)
            });
        }

        var detail = new EntityMetadataDetailDto
        {
            EntityName = entityType.Name,
            Endpoint = $"/api/entity/{entityType.Name}",
            CreateDto = EntityReflectionHelper.GetCreateDtoType(entityType.Name)?.Name,
            UpdateDto = EntityReflectionHelper.GetUpdateDtoType(entityType.Name)?.Name,
            SupportedOperations =
            [
                $"GET /api/entity/{entityType.Name}",
                $"GET /api/entity/{entityType.Name}/{{id}}",
                $"POST /api/entity/{entityType.Name}",
                $"PUT /api/entity/{entityType.Name}/{{id}}",
                $"DELETE /api/entity/{entityType.Name}/{{id}}"
            ],
            Properties = GetPropertiesMetadata(entityType)
        };

        return Ok(detail);
    }

    /// <summary>
    /// Obtiene plantillas de body (create/update) para todas las entidades.
    /// </summary>
    [HttpGet("dtos")]
    [ProducesResponseType(typeof(IEnumerable<EntityDtoSchemaMetadataDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public ActionResult<IEnumerable<EntityDtoSchemaMetadataDto>> GetAllDtoSchemas()
    {
        var entities = EntityReflectionHelper.GetAllEntities()
            .Values
            .OrderBy(e => e.Name)
            .Select(BuildEntityDtoSchemaMetadata)
            .ToList();

        return Ok(entities);
    }

    /// <summary>
    /// Obtiene plantilla de body (create/update) para una entidad específica.
    /// </summary>
    /// <param name="entityName">Nombre de la entidad (ej: Categoria, Sucursal, Producto).</param>
    [HttpGet("{entityName}/dtos")]
    [ProducesResponseType(typeof(EntityDtoSchemaMetadataDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MetadataNotFoundDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public ActionResult<EntityDtoSchemaMetadataDto> GetEntityDtoSchema(string entityName)
    {
        var entities = EntityReflectionHelper.GetAllEntities();
        if (!entities.TryGetValue(entityName, out var entityType))
        {
            return NotFound(new MetadataNotFoundDto
            {
                Message = $"Entidad '{entityName}' no encontrada.",
                AvailableEntities = entities.Keys.OrderBy(x => x)
            });
        }

        return Ok(BuildEntityDtoSchemaMetadata(entityType));
    }

    private static EntityDtoSchemaMetadataDto BuildEntityDtoSchemaMetadata(Type entityType)
    {
        var createDto = EntityReflectionHelper.GetCreateDtoType(entityType.Name);
        var updateDto = EntityReflectionHelper.GetUpdateDtoType(entityType.Name);

        return new EntityDtoSchemaMetadataDto
        {
            EntityName = entityType.Name,
            CreateDtoName = createDto?.Name,
            CreateBodyTemplate = createDto != null ? BuildBodyTemplate(createDto) : new Dictionary<string, object?>(),
            UpdateDtoName = updateDto?.Name,
            UpdateBodyTemplate = updateDto != null ? BuildBodyTemplate(updateDto) : new Dictionary<string, object?>()
        };
    }

    private static Dictionary<string, object?> BuildBodyTemplate(Type dtoType)
    {
        var nullability = new NullabilityInfoContext();
        var template = new Dictionary<string, object?>();

        foreach (var prop in dtoType.GetProperties(BindingFlags.Public | BindingFlags.Instance).OrderBy(p => p.Name))
        {
            var nullInfo = nullability.Create(prop);
            var isNullable = nullInfo.WriteState == NullabilityState.Nullable || Nullable.GetUnderlyingType(prop.PropertyType) != null;
            var key = JsonNamingPolicy.CamelCase.ConvertName(prop.Name);
            template[key] = GetTemplateValue(prop.PropertyType, isNullable, prop.Name);
        }

        return template;
    }

    private static object? GetTemplateValue(Type type, bool isNullable, string propName)
    {
        var targetType = Nullable.GetUnderlyingType(type) ?? type;

        if (targetType == typeof(string))
        {
            if (propName.Equals("RowVersion", StringComparison.OrdinalIgnoreCase))
                return "BASE64_ROW_VERSION";

            return isNullable ? null : string.Empty;
        }

        if (targetType == typeof(int) || targetType == typeof(long) || targetType == typeof(short) || targetType == typeof(byte))
            return 0;

        if (targetType == typeof(decimal) || targetType == typeof(double) || targetType == typeof(float))
            return 0;

        if (targetType == typeof(bool))
            return true;

        if (targetType == typeof(DateTime) || targetType == typeof(DateTimeOffset))
            return DateTime.UtcNow;

        if (targetType == typeof(Guid))
            return Guid.Empty;

        if (targetType == typeof(byte[]))
            return "BASE64_ROW_VERSION";

        return isNullable ? null : string.Empty;
    }

    private static IEnumerable<EntityPropertyMetadataDto> GetPropertiesMetadata(Type entityType)
    {
        var nullability = new NullabilityInfoContext();

        return entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.Name is not "Id" and not "CreatedAt" and not "UpdatedAt" and not "IsDeleted")
            .Select(p =>
            {
                var isCollection = p.PropertyType != typeof(string) && typeof(IEnumerable).IsAssignableFrom(p.PropertyType);
                var propertyType = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
                var isNavigation = typeof(Entity).IsAssignableFrom(propertyType) ||
                                   (isCollection && IsEntityCollection(p.PropertyType));

                var nullInfo = nullability.Create(p);
                var isNullable = nullInfo.WriteState == NullabilityState.Nullable || Nullable.GetUnderlyingType(p.PropertyType) != null;

                return new EntityPropertyMetadataDto
                {
                    Name = p.Name,
                    Type = GetFriendlyTypeName(p.PropertyType),
                    IsNullable = isNullable,
                    IsNavigation = isNavigation,
                    IsCollection = isCollection
                };
            })
            .OrderBy(p => p.Name)
            .ToList();
    }

    private static bool IsEntityCollection(Type type)
    {
        if (!type.IsGenericType)
            return false;

        var genericArg = type.GetGenericArguments().FirstOrDefault();
        return genericArg != null && typeof(Entity).IsAssignableFrom(genericArg);
    }

    private static string GetFriendlyTypeName(Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type);
        if (underlying != null)
            return $"{underlying.Name}?";

        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ICollection<>))
        {
            var arg = type.GetGenericArguments()[0];
            return $"ICollection<{arg.Name}>";
        }

        if (type.IsArray && type.GetElementType() == typeof(byte))
            return "byte[]";

        return type.Name;
    }
}
