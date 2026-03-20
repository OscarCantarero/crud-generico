namespace EjercicioAcademiaCRUDGenerico.Application.DTOs;

public class EntityResponseDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Dictionary<string, object?> Data { get; set; } = new();
}
