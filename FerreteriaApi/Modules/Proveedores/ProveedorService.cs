using FerreteriaApi.Data;
using FerreteriaApi.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FerreteriaApi.Modules.Proveedores;

public interface IProveedorService
{
    Task<List<ProveedorDto>> GetAllAsync();
    Task<ProveedorDto?> GetByIdAsync(int id);
    Task<ProveedorDto> CreateAsync(ProveedorCreateDto dto);
    Task<bool> UpdateAsync(int id, ProveedorUpdateDto dto);
    Task<bool> DesactivarAsync(int id);
}

public class ProveedorService(AppDbContext db) : IProveedorService
{
    public async Task<List<ProveedorDto>> GetAllAsync()
        => await db.Proveedores
            .OrderBy(p => p.Nombre)
            .Select(p => new ProveedorDto(p.ProveedorId, p.Nombre, p.Contacto, p.Telefono, p.Email, p.ProductosQueSuministra, p.Activo))
            .ToListAsync();

    public async Task<ProveedorDto?> GetByIdAsync(int id)
        => await db.Proveedores
            .Where(p => p.ProveedorId == id)
            .Select(p => new ProveedorDto(p.ProveedorId, p.Nombre, p.Contacto, p.Telefono, p.Email, p.ProductosQueSuministra, p.Activo))
            .FirstOrDefaultAsync();

    public async Task<ProveedorDto> CreateAsync(ProveedorCreateDto dto)
    {
        var proveedor = new Proveedor
        {
            Nombre = dto.Nombre,
            Contacto = dto.Contacto,
            Telefono = dto.Telefono,
            Email = dto.Email,
            ProductosQueSuministra = dto.ProductosQueSuministra,
            Activo = true
        };
        db.Proveedores.Add(proveedor);
        await db.SaveChangesAsync();
        return (await GetByIdAsync(proveedor.ProveedorId))!;
    }

    public async Task<bool> UpdateAsync(int id, ProveedorUpdateDto dto)
    {
        var proveedor = await db.Proveedores.FindAsync(id);
        if (proveedor is null) return false;

        proveedor.Nombre = dto.Nombre;
        proveedor.Contacto = dto.Contacto;
        proveedor.Telefono = dto.Telefono;
        proveedor.Email = dto.Email;
        proveedor.ProductosQueSuministra = dto.ProductosQueSuministra;
        proveedor.Activo = dto.Activo;

        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DesactivarAsync(int id)
    {
        var proveedor = await db.Proveedores.FindAsync(id);
        if (proveedor is null) return false;

        proveedor.Activo = false;
        await db.SaveChangesAsync();
        return true;
    }
}
