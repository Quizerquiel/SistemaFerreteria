using FerreteriaApi.Common;
using FerreteriaApi.Data;
using FerreteriaApi.Modules.Asistencia;
using FerreteriaApi.Modules.Caja;
using FerreteriaApi.Modules.Clientes;
using FerreteriaApi.Modules.Compras;
using FerreteriaApi.Modules.Cotizaciones;
using FerreteriaApi.Modules.Inventario;
using FerreteriaApi.Modules.Productos;
using FerreteriaApi.Modules.Proveedores;
using FerreteriaApi.Modules.Reportes;
using FerreteriaApi.Modules.Usuarios;
using FerreteriaApi.Modules.Ventas;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Sistema sin login: un unico administrador controla todo el sistema, sin JWT ni roles.
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IProveedorService, ProveedorService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<ICompraService, CompraService>();
builder.Services.AddScoped<IInventarioService, InventarioService>();
builder.Services.AddScoped<IVentaService, VentaService>();
builder.Services.AddScoped<ICotizacionService, CotizacionService>();
builder.Services.AddScoped<ICierreCajaService, CierreCajaService>();
builder.Services.AddScoped<IAsistenciaService, AsistenciaService>();
builder.Services.AddScoped<IReporteService, ReporteService>();

builder.Services.AddCors(options =>
{
    // Abierto para el demo local (frontend en otro puerto); restringir por dominio antes de producción.
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // UI de prueba de endpoints en /swagger
}

app.UseHttpsRedirection();

app.UseCors();

// Traduce las reglas de negocio rechazadas por triggers de SQL Server (RAISERROR) a un
// 400 con mensaje legible, en vez del 500 con stack trace crudo que darian por defecto.
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (NegocioException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
});

app.MapControllers();

app.Run();
