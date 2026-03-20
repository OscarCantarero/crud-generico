namespace EjercicioAcademiaCRUDGenerico.Application.DTOs.Producto;

public class UpdateProductoDto : UpdateEntityDto
{
    public string Nombre { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public decimal Precio { get; set; }
    public bool Activo { get; set; } = true;
}
