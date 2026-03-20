namespace EjercicioAcademiaCRUDGenerico.Application.DTOs;

public class EntityListResponseDto
{
    public int Count { get; set; }
    public IEnumerable<EntityResponseDto> Data { get; set; } = [];
}
