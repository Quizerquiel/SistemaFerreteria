using FerreteriaApi.Data;
using FerreteriaApi.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FerreteriaApi.Modules.Usuarios;

public interface IUsuarioService
{
    Task<List<UsuarioDto>> GetAllAsync();
    Task<UsuarioDto?> GetByIdAsync(int id);
    Task<UsuarioDto> CreateAsync(UsuarioCreateDto dto);
    Task<bool> UpdateAsync(int id, UsuarioUpdateDto dto);
}

public class UsuarioService(AppDbContext db) : IUsuarioService
{
    public async Task<List<UsuarioDto>> GetAllAsync()
        => await db.Usuarios
            .OrderBy(u => u.NombreCompleto)
            .Select(u => new UsuarioDto(u.UsuarioId, u.NombreCompleto, u.NombreUsuario, u.RolId, u.Rol.Nombre, u.SucursalId, u.Sucursal == null ? null : u.Sucursal.Nombre, u.Activo))
            .ToListAsync();

    public async Task<UsuarioDto?> GetByIdAsync(int id)
        => await db.Usuarios
            .Where(u => u.UsuarioId == id)
            .Select(u => new UsuarioDto(u.UsuarioId, u.NombreCompleto, u.NombreUsuario, u.RolId, u.Rol.Nombre, u.SucursalId, u.Sucursal == null ? null : u.Sucursal.Nombre, u.Activo))
            .FirstOrDefaultAsync();

    public async Task<UsuarioDto> CreateAsync(UsuarioCreateDto dto)
    {
        var usuario = new Usuario
        {
            NombreCompleto = dto.NombreCompleto,
            NombreUsuario = dto.NombreUsuario,
            // El sistema no tiene login; se guarda un valor no utilizable como marcador de la columna NOT NULL.
            PasswordHash = "SIN-LOGIN",
            RolId = dto.RolId,
            SucursalId = dto.SucursalId,
            Activo = true
        };
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();
        return (await GetByIdAsync(usuario.UsuarioId))!;
    }

    public async Task<bool> UpdateAsync(int id, UsuarioUpdateDto dto)
    {
        var usuario = await db.Usuarios.FindAsync(id);
        if (usuario is null) return false;

        usuario.NombreCompleto = dto.NombreCompleto;
        usuario.RolId = dto.RolId;
        usuario.SucursalId = dto.SucursalId;
        usuario.Activo = dto.Activo;

        await db.SaveChangesAsync();
        return true;
    }
}
