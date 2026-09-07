using FerreteriaApi.Data;
using Microsoft.EntityFrameworkCore;
using Entidad = FerreteriaApi.Data.Entities.Asistencia;

namespace FerreteriaApi.Modules.Asistencia;

public interface IAsistenciaService
{
    Task<List<AsistenciaDto>> GetAllAsync(DateTime? desde, DateTime? hasta);
    Task<AsistenciaDto> RegistrarAsync(AsistenciaCreateDto dto);
}

public class AsistenciaService(AppDbContext db) : IAsistenciaService
{
    public async Task<List<AsistenciaDto>> GetAllAsync(DateTime? desde, DateTime? hasta)
    {
        var query = db.Asistencia.AsQueryable();
        if (desde is not null) query = query.Where(a => a.FechaHora >= desde);
        if (hasta is not null) query = query.Where(a => a.FechaHora <= hasta);

        return await query
            .OrderByDescending(a => a.FechaHora)
            .Select(a => new AsistenciaDto(a.AsistenciaId, a.UsuarioId, a.Usuario.NombreCompleto, a.FechaHora, a.TipoRegistro))
            .ToListAsync();
    }

    public async Task<AsistenciaDto> RegistrarAsync(AsistenciaCreateDto dto)
    {
        var registro = new Entidad { UsuarioId = dto.UsuarioId, TipoRegistro = dto.TipoRegistro };
        db.Asistencia.Add(registro);
        await db.SaveChangesAsync();

        var usuario = await db.Usuarios.Where(u => u.UsuarioId == dto.UsuarioId).Select(u => u.NombreCompleto).FirstAsync();
        return new AsistenciaDto(registro.AsistenciaId, registro.UsuarioId, usuario, registro.FechaHora, registro.TipoRegistro);
    }
}
