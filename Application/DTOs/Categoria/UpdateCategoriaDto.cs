namespace EjercicioAcademiaCRUDGenerico.Application.DTOs.Categoria;

public class UpdateCategoriaDto : UpdateEntityDto
{
    public string Descripcion { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
}
