namespace EjercicioAcademiaCRUDGenerico.Shared.Exceptions;

public class EntityNotFoundException : Exception
{
    public EntityNotFoundException(string entityName, int id) 
        : base($"La entidad '{entityName}' con ID {id} no fue encontrada.") { }
}
