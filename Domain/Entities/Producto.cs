namespace EjercicioAcademiaCRUDGenerico.Domain.Entities;

/// <summary>
/// Entidad Producto - Articulo con categoría y precio.
/// </summary>
public class Producto : Entity
{
    public string Nombre { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public decimal Precio { get; set; }
    public bool Activo { get; set; } = true;
    
    public virtual Categoria? Categoria { get; set; }
}
