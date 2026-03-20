namespace EjercicioAcademiaCRUDGenerico.Application.DTOs.Supervisor;

public class CreateSupervisorDto : CreateEntityDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public int SucursalId { get; set; }
}
