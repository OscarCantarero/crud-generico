namespace EjercicioAcademiaCRUDGenerico.Application.DTOs.Metadata;

public class EntityMetadataSummaryDto
{
    public string EntityName { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
    public bool HasCreateDto { get; set; }
    public bool HasUpdateDto { get; set; }
}
