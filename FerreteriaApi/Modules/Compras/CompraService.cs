using FerreteriaApi.Common;
using FerreteriaApi.Data;
using FerreteriaApi.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FerreteriaApi.Modules.Compras;

public interface ICompraService
{
    Task<List<CompraListDto>> GetAllAsync();
    Task<CompraDetailDto?> GetByIdAsync(int id);
    Task<CompraDetailDto> CreateAsync(CompraCreateDto dto);
}

public class CompraService(AppDbContext db) : ICompraService
{
    public async Task<List<CompraListDto>> GetAllAsync()
        => await db.Compras
            .OrderByDescending(c => c.FechaCompra)
            .Select(c => new CompraListDto(c.CompraId, c.Proveedor.Nombre, c.Sucursal.Nombre, c.NumeroFactura, c.FechaCompra, c.Total, c.Estado))
            .ToListAsync();

    public async Task<CompraDetailDto?> GetByIdAsync(int id)
    {
        var compra = await db.Compras
            .Where(c => c.CompraId == id)
            .Select(c => new CompraDetailDto(
                c.CompraId, c.ProveedorId, c.Proveedor.Nombre, c.SucursalId, c.Sucursal.Nombre,
                c.NumeroFactura, c.FechaCompra, c.Total, c.Estado,
                c.DetalleCompras.Select(d => new DetalleCompraDto(d.ProductoId, d.Producto.Nombre, d.Cantidad, d.CostoUnitario, d.Subtotal ?? 0)).ToList()))
            .FirstOrDefaultAsync();
        return compra;
    }

    public async Task<CompraDetailDto> CreateAsync(CompraCreateDto dto)
    {
        // Insertar la cabecera y el detalle en el mismo SaveChanges los deja dentro de la misma
        // transaccion implicita de EF Core; el trigger trg_DetalleCompra_AfterInsert se encarga
        // de sumar existencias, registrar el movimiento y recalcular el total.
        var compra = new Compra
        {
            ProveedorId = dto.ProveedorId,
            SucursalId = dto.SucursalId,
            UsuarioId = AppConstants.AdminUsuarioId,
            NumeroFactura = dto.NumeroFactura,
            Estado = "Completada"
        };
        db.Compras.Add(compra);
        await db.SaveChangesAsync();

        db.DetalleCompras.AddRange(dto.Detalle.Select(d => new DetalleCompra
        {
            CompraId = compra.CompraId,
            ProductoId = d.ProductoId,
            Cantidad = d.Cantidad,
            CostoUnitario = d.CostoUnitario
        }));
        await db.SaveChangesAsync();

        return (await GetByIdAsync(compra.CompraId))!;
    }
}
