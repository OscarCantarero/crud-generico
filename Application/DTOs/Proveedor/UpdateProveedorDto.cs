namespace EjercicioAcademiaCRUDGenerico.Application.DTOs.Proveedor;

public class UpdateProveedorDto : UpdateEntityDto
{
    public string Nombre { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string Correo { get; set; } = string.Empty;
}
