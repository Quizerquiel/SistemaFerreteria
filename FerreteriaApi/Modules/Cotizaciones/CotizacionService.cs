using FerreteriaApi.Common;
using FerreteriaApi.Data;
using FerreteriaApi.Data.Entities;
using FerreteriaApi.Modules.Ventas;
using Microsoft.EntityFrameworkCore;

namespace FerreteriaApi.Modules.Cotizaciones;

public record ConvertirEnVentaDto(string TipoPago, string? NumeroComprobante);

public interface ICotizacionService
{
    Task<List<CotizacionListDto>> GetAllAsync();
    Task<CotizacionDetailDto?> GetByIdAsync(int id);
    Task<CotizacionDetailDto> CreateAsync(CotizacionCreateDto dto);
    Task<bool> ActualizarEstadoAsync(int id, CotizacionEstadoUpdateDto dto);
    Task<VentaDetailDto?> ConvertirEnVentaAsync(int id, ConvertirEnVentaDto dto);
}

public class CotizacionService(AppDbContext db, IVentaService ventaService) : ICotizacionService
{
    public async Task<List<CotizacionListDto>> GetAllAsync()
        => await db.Cotizaciones
            .OrderByDescending(c => c.FechaCotizacion)
            .Select(c => new CotizacionListDto(
                c.CotizacionId,
                c.Cliente == null ? (c.NombreContacto ?? "Consumidor final") : c.Cliente.Nombre,
                c.FechaCotizacion,
                c.FechaVencimiento,
                c.Estado,
                c.Total))
            .ToListAsync();

    public async Task<CotizacionDetailDto?> GetByIdAsync(int id)
    {
        // AsNoTracking por el mismo motivo que en VentaService.GetByIdAsync: esta consulta se
        // hace justo despues de insertar el detalle que dispara el trigger que recalcula Total.
        var cotizacion = await db.Cotizaciones.AsNoTracking().FirstOrDefaultAsync(c => c.CotizacionId == id);
        if (cotizacion is null) return null;

        var detalle = await db.DetalleCotizaciones
            .Where(d => d.CotizacionId == id)
            .Select(d => new DetalleCotizacionDto(d.ProductoId, d.Producto.Nombre, d.Cantidad, d.PrecioUnitario, d.Subtotal ?? 0))
            .ToListAsync();

        var clienteNombre = cotizacion.ClienteId is null
            ? (cotizacion.NombreContacto ?? "Consumidor final")
            : await db.Clientes.Where(c => c.ClienteId == cotizacion.ClienteId).Select(c => c.Nombre).FirstAsync();

        return new CotizacionDetailDto(
            cotizacion.CotizacionId, cotizacion.ClienteId, clienteNombre, cotizacion.SucursalId,
            cotizacion.NombreContacto, cotizacion.FechaCotizacion, cotizacion.FechaVencimiento,
            cotizacion.Estado, cotizacion.Total, detalle);
    }

    public async Task<CotizacionDetailDto> CreateAsync(CotizacionCreateDto dto)
    {
        var cotizacion = new Cotizacion
        {
            ClienteId = dto.ClienteId,
            SucursalId = dto.SucursalId,
            UsuarioId = AppConstants.AdminUsuarioId,
            NombreContacto = dto.NombreContacto,
            FechaVencimiento = dto.FechaVencimiento,
            Estado = "Vigente"
        };
        db.Cotizaciones.Add(cotizacion);
        await db.SaveChangesAsync();

        db.DetalleCotizaciones.AddRange(dto.Detalle.Select(d => new DetalleCotizacion
        {
            CotizacionId = cotizacion.CotizacionId,
            ProductoId = d.ProductoId,
            Cantidad = d.Cantidad,
            PrecioUnitario = d.PrecioUnitario
        }));
        // el trigger trg_DetalleCotizacion_AfterInsert recalcula el total
        await db.SaveChangesAsync();

        return (await GetByIdAsync(cotizacion.CotizacionId))!;
    }

    public async Task<bool> ActualizarEstadoAsync(int id, CotizacionEstadoUpdateDto dto)
    {
        var cotizacion = await db.Cotizaciones.FindAsync(id);
        if (cotizacion is null) return false;

        cotizacion.Estado = dto.Estado;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<VentaDetailDto?> ConvertirEnVentaAsync(int id, ConvertirEnVentaDto dto)
    {
        var cotizacion = await db.Cotizaciones.FirstOrDefaultAsync(c => c.CotizacionId == id);
        if (cotizacion is null || cotizacion.Estado is "Rechazada" or "Vencida") return null;

        var detalle = await db.DetalleCotizaciones.Where(d => d.CotizacionId == id).ToListAsync();
        if (detalle.Count == 0) return null;

        var venta = await ventaService.CreateAsync(new VentaCreateDto(
            cotizacion.SucursalId,
            cotizacion.ClienteId,
            cotizacion.CotizacionId,
            dto.TipoPago,
            dto.NumeroComprobante,
            0,
            detalle.Select(d => new DetalleVentaItemDto(d.ProductoId, d.Cantidad, d.PrecioUnitario)).ToList()));

        cotizacion.Estado = "Aprobada";
        await db.SaveChangesAsync();

        return venta;
    }
}
