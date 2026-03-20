using EjercicioAcademiaCRUDGenerico.Application.DTOs.Sucursal;
using FluentValidation;

namespace EjercicioAcademiaCRUDGenerico.Application.Validators;

public class UpdateSucursalValidator : AbstractValidator<UpdateSucursalDto>
{
    public UpdateSucursalValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El ID debe ser válido");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres");

        RuleFor(x => x.Ubicacion)
            .NotEmpty().WithMessage("La ubicación es requerida")
            .MaximumLength(500).WithMessage("La ubicación no puede exceder 500 caracteres");
    }
}
