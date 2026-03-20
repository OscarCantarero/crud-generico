namespace EjercicioAcademiaCRUDGenerico.Application.DTOs.Categoria;

public class CreateCategoriaDto : CreateEntityDto
{
    public string Descripcion { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
}
