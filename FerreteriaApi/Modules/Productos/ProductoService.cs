using FerreteriaApi.Data;
using FerreteriaApi.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FerreteriaApi.Modules.Productos;

public interface IProductoService
{
    Task<List<ProductoListDto>> GetAllAsync();
    Task<ProductoDetailDto?> GetByIdAsync(int id);
    Task<List<ProductoBusquedaDto>> BuscarAsync(string texto, int sucursalId);
    Task<ProductoDetailDto> CreateAsync(ProductoCreateDto dto);
    Task<bool> UpdateAsync(int id, ProductoUpdateDto dto);
    Task<bool> DesactivarAsync(int id);
}

public class ProductoService(AppDbContext db) : IProductoService
{
    public async Task<List<ProductoListDto>> GetAllAsync()
    {
        return await db.Productos
            .OrderBy(p => p.Nombre)
            .Select(p => new ProductoListDto(
                p.ProductoId,
                p.Sku,
                p.CodigoBarras,
                p.Nombre,
                p.Categoria.Nombre,
                p.Marca == null ? null : p.Marca.Nombre,
                p.UnidadMedida.Abreviatura,
                p.PrecioVenta,
                p.Existencia.Sum(e => (decimal?)e.CantidadActual) ?? 0,
                p.StockMinimo,
                p.Activo))
            .ToListAsync();
    }

    public async Task<ProductoDetailDto?> GetByIdAsync(int id)
    {
        return await db.Productos
            .Where(p => p.ProductoId == id)
            .Select(p => new ProductoDetailDto(
                p.ProductoId,
                p.Sku,
                p.CodigoBarras,
                p.Nombre,
                p.Descripcion,
                p.CategoriaId,
                p.Categoria.Nombre,
                p.MarcaId,
                p.Marca == null ? null : p.Marca.Nombre,
                p.UnidadMedidaId,
                p.UnidadMedida.Nombre,
                p.PrecioCompra,
                p.PrecioVenta,
                p.PrecioMayoreo,
                p.CantidadMayoreo,
                p.StockMinimo,
                p.Existencia.Sum(e => (decimal?)e.CantidadActual) ?? 0,
                p.Activo))
            .FirstOrDefaultAsync();
    }

    public async Task<List<ProductoBusquedaDto>> BuscarAsync(string texto, int sucursalId)
    {
        var termino = texto.Trim();
        return await db.Productos
            .Where(p => p.Activo && (p.Nombre.Contains(termino) || p.Sku.Contains(termino) || (p.CodigoBarras != null && p.CodigoBarras.Contains(termino))))
            .OrderBy(p => p.Nombre)
            .Take(20)
            .Select(p => new ProductoBusquedaDto(
                p.ProductoId,
                p.Sku,
                p.CodigoBarras,
                p.Nombre,
                p.PrecioVenta,
                p.PrecioMayoreo,
                p.CantidadMayoreo,
                p.Existencia.Where(e => e.SucursalId == sucursalId).Select(e => (decimal?)e.CantidadActual).FirstOrDefault() ?? 0))
            .ToListAsync();
    }

    public async Task<ProductoDetailDto> CreateAsync(ProductoCreateDto dto)
    {
        var producto = new Producto
        {
            Sku = dto.Sku,
            CodigoBarras = dto.CodigoBarras,
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            CategoriaId = dto.CategoriaId,
            MarcaId = dto.MarcaId,
            UnidadMedidaId = dto.UnidadMedidaId,
            PrecioCompra = dto.PrecioCompra,
            PrecioVenta = dto.PrecioVenta,
            PrecioMayoreo = dto.PrecioMayoreo,
            CantidadMayoreo = dto.CantidadMayoreo,
            StockMinimo = dto.StockMinimo,
            Activo = true
        };
        db.Productos.Add(producto);
        await db.SaveChangesAsync();

        // Crea la existencia en todas las sucursales activas, en cero, para que el producto
        // quede visible de inmediato en inventario y solo falte registrar la compra inicial.
        var sucursalIds = await db.Sucursales.Where(s => s.Activo).Select(s => s.SucursalId).ToListAsync();
        db.Existencias.AddRange(sucursalIds.Select(sid => new Existencia { ProductoId = producto.ProductoId, SucursalId = sid, CantidadActual = 0 }));
        await db.SaveChangesAsync();

        return (await GetByIdAsync(producto.ProductoId))!;
    }

    public async Task<bool> UpdateAsync(int id, ProductoUpdateDto dto)
    {
        var producto = await db.Productos.FindAsync(id);
        if (producto is null) return false;

        producto.Sku = dto.Sku;
        producto.CodigoBarras = dto.CodigoBarras;
        producto.Nombre = dto.Nombre;
        producto.Descripcion = dto.Descripcion;
        producto.CategoriaId = dto.CategoriaId;
        producto.MarcaId = dto.MarcaId;
        producto.UnidadMedidaId = dto.UnidadMedidaId;
        producto.PrecioCompra = dto.PrecioCompra;
        producto.PrecioVenta = dto.PrecioVenta;
        producto.PrecioMayoreo = dto.PrecioMayoreo;
        producto.CantidadMayoreo = dto.CantidadMayoreo;
        producto.StockMinimo = dto.StockMinimo;
        producto.Activo = dto.Activo;

        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DesactivarAsync(int id)
    {
        var producto = await db.Productos.FindAsync(id);
        if (producto is null) return false;

        producto.Activo = false;
        await db.SaveChangesAsync();
        return true;
    }
}
