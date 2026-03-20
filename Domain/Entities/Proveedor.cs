namespace EjercicioAcademiaCRUDGenerico.Domain.Entities;

public class Proveedor : Entity
{
    public string Nombre { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string Correo { get; set; } = string.Empty;
}
