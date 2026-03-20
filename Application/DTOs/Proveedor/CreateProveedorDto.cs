namespace EjercicioAcademiaCRUDGenerico.Application.DTOs.Proveedor;

public class CreateProveedorDto : CreateEntityDto
{
    public string Nombre { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string Correo { get; set; } = string.Empty;
}
