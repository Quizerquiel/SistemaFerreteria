using FerreteriaApi.Common;
using FerreteriaApi.Data;
using FerreteriaApi.Data.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FerreteriaApi.Modules.Ventas;

public interface IVentaService
{
    Task<List<VentaListDto>> GetAllAsync(DateTime? desde, DateTime? hasta);
    Task<VentaDetailDto?> GetByIdAsync(int id);
    Task<VentaDetailDto> CreateAsync(VentaCreateDto dto);
    Task<bool> AnularAsync(int id);
    Task<bool> RegistrarPagoAsync(int ventaId, PagoVentaCreateDto dto);
    Task<bool> RegistrarDevolucionAsync(int ventaId, DevolucionVentaCreateDto dto);
}

public class VentaService(AppDbContext db) : IVentaService
{
    public async Task<List<VentaListDto>> GetAllAsync(DateTime? desde, DateTime? hasta)
    {
        var query = db.Ventas.AsQueryable();
        if (desde is not null) query = query.Where(v => v.FechaVenta >= desde);
        if (hasta is not null) query = query.Where(v => v.FechaVenta <= hasta);

        return await query
            .OrderByDescending(v => v.FechaVenta)
            .Select(v => new VentaListDto(
                v.VentaId,
                v.Cliente == null ? null : v.Cliente.Nombre,
                v.Sucursal.Nombre,
                v.TipoPago,
                v.NumeroComprobante,
                v.FechaVenta,
                v.Total ?? 0,
                v.Estado))
            .ToListAsync();
    }

    public async Task<VentaDetailDto?> GetByIdAsync(int id)
    {
        // AsNoTracking: evita que EF devuelva la instancia ya trackeada (con Subtotal/Total
        // desactualizados) cuando esta consulta se hace justo despues de insertar el detalle
        // que dispara el trigger que recalcula esos campos en la base de datos.
        var venta = await db.Ventas.AsNoTracking().Where(v => v.VentaId == id).FirstOrDefaultAsync();
        if (venta is null) return null;

        var detalle = await db.DetalleVenta
            .Where(d => d.VentaId == id)
            .Select(d => new DetalleVentaDto(
                d.DetalleVentaId,
                d.ProductoId,
                d.Producto.Nombre,
                d.Cantidad,
                d.PrecioUnitario,
                d.Subtotal ?? 0,
                d.DetalleDevolucionVenta.Sum(dd => (decimal?)dd.Cantidad) ?? 0))
            .ToListAsync();

        var pagos = await db.PagosVenta
            .Where(p => p.VentaId == id)
            .OrderBy(p => p.FechaPago)
            .Select(p => new PagoVentaDto(p.PagoVentaId, p.Monto, p.FormaPago, p.FechaPago))
            .ToListAsync();

        var clienteNombre = venta.ClienteId is null ? null : await db.Clientes.Where(c => c.ClienteId == venta.ClienteId).Select(c => c.Nombre).FirstOrDefaultAsync();
        var sucursalNombre = await db.Sucursales.Where(s => s.SucursalId == venta.SucursalId).Select(s => s.Nombre).FirstAsync();

        return new VentaDetailDto(
            venta.VentaId, venta.ClienteId, clienteNombre, venta.SucursalId, sucursalNombre,
            venta.TipoPago, venta.NumeroComprobante, venta.FechaVenta, venta.Subtotal, venta.Descuento, venta.Total ?? 0,
            venta.Estado, detalle, pagos);
    }

    public async Task<VentaDetailDto> CreateAsync(VentaCreateDto dto)
    {
        // La cabecera y el detalle se insertan en el mismo SaveChanges (misma transaccion
        // implicita de EF Core); el trigger trg_DetalleVenta_AfterInsert valida existencia,
        // descuenta stock, recalcula el subtotal y aumenta el saldo del cliente si es credito.
        var venta = new Venta
        {
            SucursalId = dto.SucursalId,
            ClienteId = dto.ClienteId,
            UsuarioId = AppConstants.AdminUsuarioId,
            CotizacionId = dto.CotizacionId,
            TipoPago = dto.TipoPago,
            NumeroComprobante = dto.NumeroComprobante,
            Descuento = dto.Descuento,
            Estado = "Completada"
        };
        db.Ventas.Add(venta);
        await db.SaveChangesAsync();

        db.DetalleVenta.AddRange(dto.Detalle.Select(d => new DetalleVenta
        {
            VentaId = venta.VentaId,
            ProductoId = d.ProductoId,
            Cantidad = d.Cantidad,
            PrecioUnitario = d.PrecioUnitario
        }));

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql && sql.Number == 50000)
        {
            throw new NegocioException(sql.Message);
        }

        return (await GetByIdAsync(venta.VentaId))!;
    }

    public async Task<bool> AnularAsync(int id)
    {
        var venta = await db.Ventas.FirstOrDefaultAsync(v => v.VentaId == id);
        if (venta is null || venta.Estado == "Anulada") return false;

        var tienePagos = await db.PagosVenta.AnyAsync(p => p.VentaId == id);
        if (tienePagos) return false; // no se anula una venta con abonos ya registrados, en esta demo

        var detalle = await db.DetalleVenta.Where(d => d.VentaId == id).ToListAsync();

        foreach (var linea in detalle)
        {
            var existencia = await db.Existencias.FirstOrDefaultAsync(e => e.ProductoId == linea.ProductoId && e.SucursalId == venta.SucursalId);
            if (existencia is not null) existencia.CantidadActual += linea.Cantidad;

            db.MovimientosInventarios.Add(new MovimientosInventario
            {
                ProductoId = linea.ProductoId,
                SucursalId = venta.SucursalId,
                TipoMovimiento = "Ajuste",
                Cantidad = linea.Cantidad,
                Motivo = $"Anulación de venta #{venta.VentaId}",
                ReferenciaTipo = "Anulacion",
                ReferenciaId = venta.VentaId,
                UsuarioId = AppConstants.AdminUsuarioId
            });
        }

        if (venta.TipoPago == "Credito" && venta.ClienteId is not null)
        {
            var cliente = await db.Clientes.FirstAsync(c => c.ClienteId == venta.ClienteId);
            cliente.SaldoPendiente -= venta.Subtotal;
        }

        venta.Estado = "Anulada";
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RegistrarPagoAsync(int ventaId, PagoVentaCreateDto dto)
    {
        var venta = await db.Ventas.FirstOrDefaultAsync(v => v.VentaId == ventaId);
        if (venta is null || venta.TipoPago != "Credito" || venta.Estado != "Completada") return false;

        db.PagosVenta.Add(new PagoVenta
        {
            VentaId = ventaId,
            UsuarioId = AppConstants.AdminUsuarioId,
            Monto = dto.Monto,
            FormaPago = dto.FormaPago
        });
        await db.SaveChangesAsync(); // el trigger trg_PagosVenta_AfterInsert reduce el saldo del cliente
        return true;
    }

    public async Task<bool> RegistrarDevolucionAsync(int ventaId, DevolucionVentaCreateDto dto)
    {
        var venta = await db.Ventas.FirstOrDefaultAsync(v => v.VentaId == ventaId);
        if (venta is null || venta.Estado != "Completada") return false;

        var devolucion = new DevolucionVenta
        {
            VentaId = ventaId,
            UsuarioId = AppConstants.AdminUsuarioId,
            Motivo = dto.Motivo
        };
        db.DevolucionesVenta.Add(devolucion);
        await db.SaveChangesAsync();

        var detalleVentaIds = dto.Detalle.Select(d => d.DetalleVentaId).ToList();
        var lineasVenta = await db.DetalleVenta
            .Where(d => d.VentaId == ventaId && detalleVentaIds.Contains(d.DetalleVentaId))
            .Select(d => new { d.DetalleVentaId, d.ProductoId, d.PrecioUnitario, d.Cantidad, YaDevuelto = d.DetalleDevolucionVenta.Sum(dd => (decimal?)dd.Cantidad) ?? 0 })
            .ToListAsync();

        if (lineasVenta.Count != dto.Detalle.Count) return false;

        // Evita devolver mas unidades de las que realmente se vendieron en esa linea.
        var excedeDisponible = dto.Detalle.Any(item =>
        {
            var linea = lineasVenta.First(l => l.DetalleVentaId == item.DetalleVentaId);
            return item.Cantidad > linea.Cantidad - linea.YaDevuelto;
        });
        if (excedeDisponible) return false;

        db.DetalleDevolucionVenta.AddRange(dto.Detalle.Select(item =>
        {
            var linea = lineasVenta.First(l => l.DetalleVentaId == item.DetalleVentaId);
            return new DetalleDevolucionVenta
            {
                DevolucionVentaId = devolucion.DevolucionVentaId,
                DetalleVentaId = item.DetalleVentaId,
                ProductoId = linea.ProductoId,
                Cantidad = item.Cantidad,
                PrecioUnitario = linea.PrecioUnitario
            };
        }));
        // el trigger trg_DetalleDevolucionVenta_AfterInsert repone existencia, registra el
        // movimiento y, si la venta era a credito, reduce el saldo del cliente.
        await db.SaveChangesAsync();
        return true;
    }
}
