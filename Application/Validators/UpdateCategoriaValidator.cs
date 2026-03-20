using EjercicioAcademiaCRUDGenerico.Application.DTOs.Categoria;
using FluentValidation;

namespace EjercicioAcademiaCRUDGenerico.Application.Validators;

public class UpdateCategoriaValidator : AbstractValidator<UpdateCategoriaDto>
{
    public UpdateCategoriaValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El ID debe ser válido");

        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripción es requerida")
            .MaximumLength(500).WithMessage("La descripción no puede exceder 500 caracteres");

        RuleFor(x => x.Codigo)
            .NotEmpty().WithMessage("El código es requerido")
            .MaximumLength(50).WithMessage("El código no puede exceder 50 caracteres");
    }
}
