using EjercicioAcademiaCRUDGenerico.Application.DTOs.Proveedor;
using FluentValidation;

namespace EjercicioAcademiaCRUDGenerico.Application.Validators;

public class CreateProveedorValidator : AbstractValidator<CreateProveedorDto>
{
    public CreateProveedorValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres");

        RuleFor(x => x.Correo)
            .NotEmpty().WithMessage("El correo es requerido")
            .EmailAddress().WithMessage("El formato del correo no es válido")
            .MaximumLength(255).WithMessage("El correo no puede exceder 255 caracteres");

        RuleFor(x => x.Telefono)
            .MaximumLength(20).WithMessage("El teléfono no puede exceder 20 caracteres")
            .When(x => !string.IsNullOrWhiteSpace(x.Telefono));
    }
}
