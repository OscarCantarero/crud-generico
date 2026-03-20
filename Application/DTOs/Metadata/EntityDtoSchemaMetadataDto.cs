namespace EjercicioAcademiaCRUDGenerico.Application.DTOs.Metadata;

public class EntityDtoSchemaMetadataDto
{
    public string EntityName { get; set; } = string.Empty;
    public string? CreateDtoName { get; set; }
    public Dictionary<string, object?> CreateBodyTemplate { get; set; } = new();
    public string? UpdateDtoName { get; set; }
    public Dictionary<string, object?> UpdateBodyTemplate { get; set; } = new();
}
