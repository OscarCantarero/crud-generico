namespace EjercicioAcademiaCRUDGenerico.Application.DTOs.Sucursal;

public class CreateSucursalDto : CreateEntityDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}
