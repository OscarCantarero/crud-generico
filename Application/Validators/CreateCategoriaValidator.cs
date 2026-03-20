using EjercicioAcademiaCRUDGenerico.Application.DTOs.Categoria;
using FluentValidation;

namespace EjercicioAcademiaCRUDGenerico.Application.Validators;

public class CreateCategoriaValidator : AbstractValidator<CreateCategoriaDto>
{
    public CreateCategoriaValidator()
    {
        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripción es requerida")
            .MaximumLength(500).WithMessage("La descripción no puede exceder 500 caracteres");

        RuleFor(x => x.Codigo)
            .NotEmpty().WithMessage("El código es requerido")
            .MaximumLength(50).WithMessage("El código no puede exceder 50 caracteres");
    }
}
