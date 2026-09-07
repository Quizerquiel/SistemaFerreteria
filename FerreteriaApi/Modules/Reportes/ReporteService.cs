using FerreteriaApi.Data;
using Microsoft.EntityFrameworkCore;

namespace FerreteriaApi.Modules.Reportes;

public interface IReporteService
{
    Task<VentasPorRangoDto> GetVentasPorRangoAsync(DateTime desde, DateTime hasta);
    Task<List<ProductoMasVendidoDto>> GetProductosMasVendidosAsync(DateTime desde, DateTime hasta, int top);
    Task<List<ProductoStockBajoDto>> GetProductosStockBajoAsync();
    Task<List<CuentaPorCobrarDto>> GetCuentasPorCobrarAsync();
    Task<List<CompraPorProveedorDto>> GetComprasPorProveedorAsync(DateTime desde, DateTime hasta);
    Task<UtilidadEstimadaDto> GetUtilidadEstimadaAsync(DateTime desde, DateTime hasta);
}

public class ReporteService(AppDbContext db) : IReporteService
{
    public async Task<VentasPorRangoDto> GetVentasPorRangoAsync(DateTime desde, DateTime hasta)
    {
        var ventas = await db.Ventas
            .Where(v => v.Estado == "Completada" && v.FechaVenta >= desde && v.FechaVenta <= hasta)
            .Select(v => new { v.FechaVenta, Total = v.Total ?? 0 })
            .ToListAsync();

        var porDia = ventas
            .GroupBy(v => DateOnly.FromDateTime(v.FechaVenta))
            .OrderBy(g => g.Key)
            .Select(g => new VentasPorDiaDto(g.Key, g.Count(), g.Sum(v => v.Total)))
            .ToList();

        var totalVentas = ventas.Sum(v => v.Total);
        var cantidad = ventas.Count;
        var ticketPromedio = cantidad == 0 ? 0 : totalVentas / cantidad;

        return new VentasPorRangoDto(totalVentas, cantidad, ticketPromedio, porDia);
    }

    public async Task<List<ProductoMasVendidoDto>> GetProductosMasVendidosAsync(DateTime desde, DateTime hasta, int top)
        => await db.DetalleVenta
            .Where(d => d.Venta.Estado == "Completada" && d.Venta.FechaVenta >= desde && d.Venta.FechaVenta <= hasta)
            .GroupBy(d => new { d.ProductoId, d.Producto.Sku, d.Producto.Nombre })
            .Select(g => new ProductoMasVendidoDto(g.Key.ProductoId, g.Key.Sku, g.Key.Nombre, g.Sum(d => d.Cantidad), g.Sum(d => d.Subtotal ?? 0)))
            .OrderByDescending(p => p.CantidadVendida)
            .Take(top)
            .ToListAsync();

    public async Task<List<ProductoStockBajoDto>> GetProductosStockBajoAsync()
    {
        var productos = await db.Productos
            .Where(p => p.Activo)
            .Select(p => new ProductoStockBajoDto(p.ProductoId, p.Sku, p.Nombre, p.Existencia.Sum(e => (decimal?)e.CantidadActual) ?? 0, p.StockMinimo))
            .ToListAsync();

        return productos.Where(p => p.StockActual < p.StockMinimo).OrderBy(p => p.Nombre).ToList();
    }

    public async Task<List<CuentaPorCobrarDto>> GetCuentasPorCobrarAsync()
        => await db.Clientes
            .Where(c => c.SaldoPendiente > 0)
            .OrderByDescending(c => c.SaldoPendiente)
            .Select(c => new CuentaPorCobrarDto(c.ClienteId, c.Nombre, c.LimiteCredito, c.SaldoPendiente))
            .ToListAsync();

    public async Task<List<CompraPorProveedorDto>> GetComprasPorProveedorAsync(DateTime desde, DateTime hasta)
        => await db.Compras
            .Where(c => c.Estado == "Completada" && c.FechaCompra >= desde && c.FechaCompra <= hasta)
            .GroupBy(c => new { c.ProveedorId, c.Proveedor.Nombre })
            .Select(g => new CompraPorProveedorDto(g.Key.ProveedorId, g.Key.Nombre, g.Count(), g.Sum(c => c.Total)))
            .OrderByDescending(p => p.TotalComprado)
            .ToListAsync();

    public async Task<UtilidadEstimadaDto> GetUtilidadEstimadaAsync(DateTime desde, DateTime hasta)
    {
        var lineas = await db.DetalleVenta
            .Where(d => d.Venta.Estado == "Completada" && d.Venta.FechaVenta >= desde && d.Venta.FechaVenta <= hasta)
            .Select(d => new { Venta = d.Subtotal ?? 0, Costo = d.Cantidad * d.Producto.PrecioCompra })
            .ToListAsync();

        var totalVentas = lineas.Sum(l => l.Venta);
        var costoEstimado = lineas.Sum(l => l.Costo);

        return new UtilidadEstimadaDto(totalVentas, costoEstimado, totalVentas - costoEstimado);
    }
}
