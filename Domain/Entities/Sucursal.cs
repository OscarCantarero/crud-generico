namespace EjercicioAcademiaCRUDGenerico.Domain.Entities;

/// <summary>
/// Entidad Sucursal - Ubicación donde se venden productos.
/// </summary>
public class Sucursal : Entity
{
    public string Nombre { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public virtual ICollection<Supervisor> Supervisores { get; set; } = [];
}
