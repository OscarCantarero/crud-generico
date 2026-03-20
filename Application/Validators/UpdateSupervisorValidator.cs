using EjercicioAcademiaCRUDGenerico.Application.DTOs.Supervisor;
using FluentValidation;

namespace EjercicioAcademiaCRUDGenerico.Application.Validators;

public class UpdateSupervisorValidator : AbstractValidator<UpdateSupervisorDto>
{
    public UpdateSupervisorValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El ID debe ser válido");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres");

        RuleFor(x => x.Correo)
            .NotEmpty().WithMessage("El correo es requerido")
            .EmailAddress().WithMessage("El formato del correo no es válido")
            .MaximumLength(255).WithMessage("El correo no puede exceder 255 caracteres");

        RuleFor(x => x.SucursalId)
            .GreaterThan(0).WithMessage("Debe seleccionar una sucursal válida");
    }
}
