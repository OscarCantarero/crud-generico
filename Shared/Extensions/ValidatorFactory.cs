using FluentValidation;
using EjercicioAcademiaCRUDGenerico.Application.DTOs.Categoria;
using EjercicioAcademiaCRUDGenerico.Application.DTOs.Sucursal;
using EjercicioAcademiaCRUDGenerico.Application.DTOs.Producto;
using EjercicioAcademiaCRUDGenerico.Application.DTOs.Proveedor;
using EjercicioAcademiaCRUDGenerico.Application.DTOs.Supervisor;
using EjercicioAcademiaCRUDGenerico.Application.Validators;

namespace EjercicioAcademiaCRUDGenerico.Shared.Extensions;

public interface IDtoValidatorFactory
{
    IValidator? GetValidator(Type dtoType);
}

public class DtoValidatorFactory : IDtoValidatorFactory
{
    private readonly IServiceProvider _serviceProvider;

    public DtoValidatorFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IValidator? GetValidator(Type dtoType)
    {
        return dtoType.Name switch
        {
            nameof(CreateCategoriaDto) => _serviceProvider.GetService(typeof(CreateCategoriaValidator)) as IValidator,
            nameof(UpdateCategoriaDto) => _serviceProvider.GetService(typeof(UpdateCategoriaValidator)) as IValidator,
            nameof(CreateSucursalDto) => _serviceProvider.GetService(typeof(CreateSucursalValidator)) as IValidator,
            nameof(UpdateSucursalDto) => _serviceProvider.GetService(typeof(UpdateSucursalValidator)) as IValidator,
            nameof(CreateProductoDto) => _serviceProvider.GetService(typeof(CreateProductoValidator)) as IValidator,
            nameof(UpdateProductoDto) => _serviceProvider.GetService(typeof(UpdateProductoValidator)) as IValidator,
            nameof(CreateSupervisorDto) => _serviceProvider.GetService(typeof(CreateSupervisorValidator)) as IValidator,
            nameof(UpdateSupervisorDto) => _serviceProvider.GetService(typeof(UpdateSupervisorValidator)) as IValidator,
            nameof(CreateProveedorDto) => _serviceProvider.GetService(typeof(CreateProveedorValidator)) as IValidator,
            nameof(UpdateProveedorDto) => _serviceProvider.GetService(typeof(UpdateProveedorValidator)) as IValidator,
            _ => null
        };
    }
}
