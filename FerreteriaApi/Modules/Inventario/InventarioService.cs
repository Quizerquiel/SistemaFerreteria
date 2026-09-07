using FerreteriaApi.Common;
using FerreteriaApi.Data;
using FerreteriaApi.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FerreteriaApi.Modules.Inventario;

public interface IInventarioService
{
    Task<List<ExistenciaDto>> GetExistenciasAsync(int? sucursalId);
    Task<List<AlertaStockDto>> GetAlertasStockBajoAsync(int? sucursalId);
    Task<List<MovimientoInventarioDto>> GetKardexAsync(int productoId);
    Task<bool> RegistrarAjusteAsync(AjusteInventarioCreateDto dto);
    Task<bool> RegistrarMermaAsync(MermaCreateDto dto);
    Task<bool> RegistrarTrasladoAsync(TrasladoCreateDto dto);
}

public class InventarioService(AppDbContext db) : IInventarioService
{
    public async Task<List<ExistenciaDto>> GetExistenciasAsync(int? sucursalId)
    {
        var query = db.Existencias.AsQueryable();
        if (sucursalId is not null) query = query.Where(e => e.SucursalId == sucursalId);

        return await query
            .OrderBy(e => e.Producto.Nombre)
            .Select(e => new ExistenciaDto(
                e.ProductoId,
                e.Producto.Sku,
                e.Producto.Nombre,
                e.SucursalId,
                e.Sucursal.Nombre,
                e.CantidadActual,
                e.Producto.StockMinimo,
                e.Ubicacion))
            .ToListAsync();
    }

    public async Task<List<AlertaStockDto>> GetAlertasStockBajoAsync(int? sucursalId)
    {
        var query = db.Existencias.AsQueryable();
        if (sucursalId is not null) query = query.Where(e => e.SucursalId == sucursalId);

        return await query
            .Where(e => e.CantidadActual < e.Producto.StockMinimo)
            .OrderBy(e => e.Producto.Nombre)
            .Select(e => new AlertaStockDto(e.ProductoId, e.Producto.Sku, e.Producto.Nombre, e.CantidadActual, e.Producto.StockMinimo))
            .ToListAsync();
    }

    public async Task<List<MovimientoInventarioDto>> GetKardexAsync(int productoId)
    {
        return await db.MovimientosInventarios
            .Where(m => m.ProductoId == productoId)
            .OrderByDescending(m => m.FechaMovimiento)
            .Select(m => new MovimientoInventarioDto(
                m.MovimientoId,
                m.ProductoId,
                m.TipoMovimiento,
                m.Cantidad,
                m.Motivo,
                m.ReferenciaTipo,
                m.ReferenciaId,
                m.Usuario.NombreCompleto,
                m.FechaMovimiento))
            .ToListAsync();
    }

    public async Task<bool> RegistrarAjusteAsync(AjusteInventarioCreateDto dto)
    {
        var existencia = await db.Existencias.FirstOrDefaultAsync(e => e.ProductoId == dto.ProductoId && e.SucursalId == dto.SucursalId);
        if (existencia is null) return false;

        var nuevaCantidad = existencia.CantidadActual + dto.Cantidad;
        if (nuevaCantidad < 0) return false;

        existencia.CantidadActual = nuevaCantidad;
        db.MovimientosInventarios.Add(new MovimientosInventario
        {
            ProductoId = dto.ProductoId,
            SucursalId = dto.SucursalId,
            TipoMovimiento = "Ajuste",
            Cantidad = dto.Cantidad,
            Motivo = dto.Motivo,
            ReferenciaTipo = "Manual",
            UsuarioId = AppConstants.AdminUsuarioId
        });
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RegistrarMermaAsync(MermaCreateDto dto)
    {
        var existencia = await db.Existencias.FirstOrDefaultAsync(e => e.ProductoId == dto.ProductoId && e.SucursalId == dto.SucursalId);
        if (existencia is null || existencia.CantidadActual < dto.Cantidad) return false;

        existencia.CantidadActual -= dto.Cantidad;
        db.MovimientosInventarios.Add(new MovimientosInventario
        {
            ProductoId = dto.ProductoId,
            SucursalId = dto.SucursalId,
            TipoMovimiento = "Merma",
            Cantidad = -dto.Cantidad,
            Motivo = dto.Motivo,
            ReferenciaTipo = "Manual",
            UsuarioId = AppConstants.AdminUsuarioId
        });
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RegistrarTrasladoAsync(TrasladoCreateDto dto)
    {
        var origen = await db.Existencias.FirstOrDefaultAsync(e => e.ProductoId == dto.ProductoId && e.SucursalId == dto.SucursalOrigenId);
        if (origen is null || origen.CantidadActual < dto.Cantidad) return false;

        var destino = await db.Existencias.FirstOrDefaultAsync(e => e.ProductoId == dto.ProductoId && e.SucursalId == dto.SucursalDestinoId);
        if (destino is null)
        {
            destino = new Existencia { ProductoId = dto.ProductoId, SucursalId = dto.SucursalDestinoId, CantidadActual = 0 };
            db.Existencias.Add(destino);
        }

        origen.CantidadActual -= dto.Cantidad;
        destino.CantidadActual += dto.Cantidad;
        await db.SaveChangesAsync(); // asegura MovimientoId consecutivos para usarlos como ReferenciaId compartido

        var movimientoSalida = new MovimientosInventario
        {
            ProductoId = dto.ProductoId,
            SucursalId = dto.SucursalOrigenId,
            TipoMovimiento = "Traslado",
            Cantidad = -dto.Cantidad,
            Motivo = dto.Motivo,
            ReferenciaTipo = "Traslado",
            UsuarioId = AppConstants.AdminUsuarioId
        };
        db.MovimientosInventarios.Add(movimientoSalida);
        await db.SaveChangesAsync();

        db.MovimientosInventarios.Add(new MovimientosInventario
        {
            ProductoId = dto.ProductoId,
            SucursalId = dto.SucursalDestinoId,
            TipoMovimiento = "Traslado",
            Cantidad = dto.Cantidad,
            Motivo = dto.Motivo,
            ReferenciaTipo = "Traslado",
            ReferenciaId = movimientoSalida.MovimientoId,
            UsuarioId = AppConstants.AdminUsuarioId
        });
        await db.SaveChangesAsync();
        return true;
    }
}
