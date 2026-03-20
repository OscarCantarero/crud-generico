namespace EjercicioAcademiaCRUDGenerico.Domain.Entities;

/// <summary>
/// Entidad Categoría - Simple sin relaciones complejas.
/// </summary>
public class Categoria : Entity
{
    public string Descripcion { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
}
