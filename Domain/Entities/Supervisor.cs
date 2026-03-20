namespace EjercicioAcademiaCRUDGenerico.Domain.Entities;

public class Supervisor : Entity
{
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public int SucursalId { get; set; }

    public virtual Sucursal? Sucursal { get; set; }
}
