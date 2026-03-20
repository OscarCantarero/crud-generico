namespace EjercicioAcademiaCRUDGenerico.Application.DTOs.Metadata;

public class EntityMetadataDetailDto
{
    public string EntityName { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
    public string? CreateDto { get; set; }
    public string? UpdateDto { get; set; }
    public IEnumerable<string> SupportedOperations { get; set; } = [];
    public IEnumerable<EntityPropertyMetadataDto> Properties { get; set; } = [];
}
