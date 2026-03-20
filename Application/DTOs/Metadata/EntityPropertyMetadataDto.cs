namespace EjercicioAcademiaCRUDGenerico.Application.DTOs.Metadata;

public class EntityPropertyMetadataDto
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public bool IsNullable { get; set; }
    public bool IsNavigation { get; set; }
    public bool IsCollection { get; set; }
}
