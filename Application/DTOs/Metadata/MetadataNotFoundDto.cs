namespace EjercicioAcademiaCRUDGenerico.Application.DTOs.Metadata;

public class MetadataNotFoundDto
{
    public string Message { get; set; } = string.Empty;
    public IEnumerable<string> AvailableEntities { get; set; } = [];
}
