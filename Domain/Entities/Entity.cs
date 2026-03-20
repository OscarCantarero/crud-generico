namespace EjercicioAcademiaCRUDGenerico.Domain.Entities;

/// <summary>
/// Clase base para todas las entidades del dominio.
/// </summary>
public abstract class Entity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// Token de concurrencia (rowversion) para control optimista.
    /// </summary>
    public byte[]? RowVersion { get; set; }
}
