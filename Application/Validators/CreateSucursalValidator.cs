using EjercicioAcademiaCRUDGenerico.Application.DTOs.Sucursal;
using FluentValidation;

namespace EjercicioAcademiaCRUDGenerico.Application.Validators;

public class CreateSucursalValidator : AbstractValidator<CreateSucursalDto>
{
    public CreateSucursalValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres");

        RuleFor(x => x.Ubicacion)
            .NotEmpty().WithMessage("La ubicación es requerida")
            .MaximumLength(500).WithMessage("La ubicación no puede exceder 500 caracteres");
    }
}
