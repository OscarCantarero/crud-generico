namespace EjercicioAcademiaCRUDGenerico.Application.DTOs;

public abstract class UpdateEntityDto
{
    public int Id { get; set; }

    /// <summary>
    /// Token de concurrencia recibido del último GET.
    /// </summary>
    public byte[]? RowVersion { get; set; }
}
