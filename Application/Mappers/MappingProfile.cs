using AutoMapper;
using EjercicioAcademiaCRUDGenerico.Application.DTOs;
using EjercicioAcademiaCRUDGenerico.Application.DTOs.Categoria;
using EjercicioAcademiaCRUDGenerico.Application.DTOs.Producto;
using EjercicioAcademiaCRUDGenerico.Application.DTOs.Proveedor;
using EjercicioAcademiaCRUDGenerico.Application.DTOs.Sucursal;
using EjercicioAcademiaCRUDGenerico.Application.DTOs.Supervisor;
using EjercicioAcademiaCRUDGenerico.Domain.Entities;

namespace EjercicioAcademiaCRUDGenerico.Application.Mappers;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Categoria Mappings
        CreateMap<CreateCategoriaDto, Categoria>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.RowVersion, opt => opt.Ignore());

        CreateMap<UpdateCategoriaDto, Categoria>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore());

        CreateMap<Categoria, EntityResponseDto>()
            .ForMember(dest => dest.Data, opt => opt.MapFrom(src => MapEntityToDict(src)));

        // Sucursal Mappings
        CreateMap<CreateSucursalDto, Sucursal>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.RowVersion, opt => opt.Ignore());

        CreateMap<UpdateSucursalDto, Sucursal>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore());

        CreateMap<Sucursal, EntityResponseDto>()
            .ForMember(dest => dest.Data, opt => opt.MapFrom(src => MapEntityToDict(src)));

        // Supervisor Mappings
        CreateMap<CreateSupervisorDto, Supervisor>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Sucursal, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.RowVersion, opt => opt.Ignore());

        CreateMap<UpdateSupervisorDto, Supervisor>()
            .ForMember(dest => dest.Sucursal, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore());

        CreateMap<Supervisor, EntityResponseDto>()
            .ForMember(dest => dest.Data, opt => opt.MapFrom(src => MapEntityToDict(src)));

        // Proveedor Mappings
        CreateMap<CreateProveedorDto, Proveedor>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.RowVersion, opt => opt.Ignore());

        CreateMap<UpdateProveedorDto, Proveedor>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore());

        CreateMap<Proveedor, EntityResponseDto>()
            .ForMember(dest => dest.Data, opt => opt.MapFrom(src => MapEntityToDict(src)));

        // Producto Mappings
        CreateMap<CreateProductoDto, Producto>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Categoria, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.RowVersion, opt => opt.Ignore());

        CreateMap<UpdateProductoDto, Producto>()
            .ForMember(dest => dest.Categoria, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore());

        CreateMap<Producto, EntityResponseDto>()
            .ForMember(dest => dest.Data, opt => opt.MapFrom(src => MapEntityToDict(src)));
    }

    private Dictionary<string, object?> MapEntityToDict<T>(T entity) where T : class
    {
        if (entity == null)
            return new();

        var properties = typeof(T).GetProperties();
        var result = new Dictionary<string, object?>();

        foreach (var prop in properties)
        {
            if (prop.Name is "Id" or "CreatedAt" or "UpdatedAt" or "IsDeleted")
                continue;

            if (prop.PropertyType != typeof(string)
                && prop.PropertyType != typeof(byte[])
                && typeof(System.Collections.IEnumerable).IsAssignableFrom(prop.PropertyType))
                continue;

            if (!IsSimpleType(prop.PropertyType))
                continue;

            var value = prop.GetValue(entity);
            result[prop.Name] = value;
        }

        return result;
    }

    private static bool IsSimpleType(Type type)
    {
        var targetType = Nullable.GetUnderlyingType(type) ?? type;

        return targetType.IsPrimitive
               || targetType.IsEnum
               || targetType == typeof(string)
               || targetType == typeof(decimal)
               || targetType == typeof(DateTime)
               || targetType == typeof(DateTimeOffset)
               || targetType == typeof(TimeSpan)
               || targetType == typeof(Guid)
               || targetType == typeof(byte[]);
    }
}
