namespace EjercicioAcademiaCRUDGenerico.Shared.Exceptions;

public class EntityValidationException : Exception
{
    public Dictionary<string, string[]> Errors { get; }

    public EntityValidationException(Dictionary<string, string[]> errors) 
        : base("Errores de validación encontrados")
    {
        Errors = errors;
    }
}
