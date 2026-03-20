using EjercicioAcademiaCRUDGenerico.Domain.Entities;
using System.Reflection;

namespace EjercicioAcademiaCRUDGenerico.Shared.Extensions;

public static class EntityReflectionHelper
{
    /// <summary>
    /// Obtiene todas las entidades del assembly
    /// </summary>
    public static Dictionary<string, Type> GetAllEntities()
    {
        var entities = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);
        
        var assembly = typeof(Entity).Assembly;
        var entityTypes = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.IsAssignableTo(typeof(Entity)))
            .ToList();

        foreach (var type in entityTypes)
        {
            entities[type.Name] = type;
        }

        return entities;
    }

    /// <summary>
    /// Obtiene el tipo de DTO correspondiente a una entidad (case-insensitive)
    /// </summary>
    public static Type? GetCreateDtoType(string entityName)
    {
        var assembly = typeof(Entity).Assembly;
        
        // Capitalizar el nombre correctamente (primera letra mayúscula)
        var capitalizedName = char.ToUpper(entityName[0]) + entityName.Substring(1).ToLower();
        
        // Intentar primero con el nombre exacto capitalizado
        var dtoType = assembly.GetType($"EjercicioAcademiaCRUDGenerico.Application.DTOs.{capitalizedName}.Create{capitalizedName}Dto");
        
        // Si no encuentra, buscar case-insensitive
        if (dtoType == null)
        {
            dtoType = assembly.GetTypes()
                .FirstOrDefault(t => 
                    t.Namespace?.Contains("Application.DTOs", StringComparison.OrdinalIgnoreCase) == true &&
                    t.Name.Equals($"Create{capitalizedName}Dto", StringComparison.OrdinalIgnoreCase));
        }

        return dtoType;
    }

    public static Type? GetUpdateDtoType(string entityName)
    {
        var assembly = typeof(Entity).Assembly;
        
        // Capitalizar el nombre correctamente (primera letra mayúscula)
        var capitalizedName = char.ToUpper(entityName[0]) + entityName.Substring(1).ToLower();
        
        // Intentar primero con el nombre exacto capitalizado
        var dtoType = assembly.GetType($"EjercicioAcademiaCRUDGenerico.Application.DTOs.{capitalizedName}.Update{capitalizedName}Dto");
        
        // Si no encuentra, buscar case-insensitive
        if (dtoType == null)
        {
            dtoType = assembly.GetTypes()
                .FirstOrDefault(t => 
                    t.Namespace?.Contains("Application.DTOs", StringComparison.OrdinalIgnoreCase) == true &&
                    t.Name.Equals($"Update{capitalizedName}Dto", StringComparison.OrdinalIgnoreCase));
        }

        return dtoType;
    }

    /// <summary>
    /// Obtiene todas las propiedades públicas de una entidad (excluyendo auditoría)
    /// </summary>
    public static Dictionary<string, object?> GetEntityProperties<T>(T entity) where T : Entity
    {
        var properties = new Dictionary<string, object?>();
        var propInfo = typeof(T).GetProperties();

        foreach (var prop in propInfo)
        {
            if (prop.Name is "Id" or "CreatedAt" or "UpdatedAt" or "IsDeleted")
                continue;

            properties[prop.Name] = prop.GetValue(entity);
        }

        return properties;
    }
}
