using EjercicioAcademiaCRUDGenerico.Application.Mappers;
using EjercicioAcademiaCRUDGenerico.Application.Services;
using EjercicioAcademiaCRUDGenerico.Application.Validators;
using EjercicioAcademiaCRUDGenerico.Domain.Entities;
using EjercicioAcademiaCRUDGenerico.Infrastructure.Data;
using EjercicioAcademiaCRUDGenerico.Infrastructure.Repositories;
using EjercicioAcademiaCRUDGenerico.Shared.Extensions;
using EjercicioAcademiaCRUDGenerico.Shared.Middleware;
using FluentValidation;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=app.db"));

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CreateCategoriaValidator>();

// Repositories genéricos
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Services genéricos
builder.Services.AddScoped(typeof(IEntityService<>), typeof(GenericEntityService<>));

// ValidatorFactory
builder.Services.AddScoped<IDtoValidatorFactory, DtoValidatorFactory>();

// Rate Limiting (global por IP)
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.ContentType = "application/json";
        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            message = "Demasiadas solicitudes. Intenta de nuevo en unos segundos.",
            statusCode = StatusCodes.Status429TooManyRequests
        }, cancellationToken: token);
    };

    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 120,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                AutoReplenishment = true
            }));
});

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "CRUD Genérico API",
        Version = "v1",
        Description = "API CRUD genérica que soporta múltiples entidades a través de un único endpoint",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Desarrollado con Clean Architecture"
        }
    });

    var xmlFile = "EjercicioAcademiaCRUDGenerico.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Migrar BD
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "CRUD Genérico API v1");
    });
}

app.UseHttpsRedirection();
app.UseRateLimiter();
app.UseAuthorization();
app.UseMiddleware<GlobalExceptionMiddleware>();
app.MapControllers();

app.Run();
