namespace EjercicioAcademiaCRUDGenerico.Application.DTOs.Metadata;

public class DtoFieldMetadataDto
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public bool IsNullable { get; set; }
}
