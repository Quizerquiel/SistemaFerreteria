using FerreteriaApi.Data;
using FerreteriaApi.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FerreteriaApi.Modules.Catalogos;

public record UnidadMedidaDto(int UnidadMedidaId, string Nombre, string Abreviatura);
public record UnidadMedidaCreateDto(string Nombre, string Abreviatura);

[ApiController]
[Route("api/[controller]")]
public class UnidadesMedidaController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<UnidadMedidaDto>>> GetAll()
        => Ok(await db.UnidadesMedida
            .OrderBy(u => u.Nombre)
            .Select(u => new UnidadMedidaDto(u.UnidadMedidaId, u.Nombre, u.Abreviatura))
            .ToListAsync());

    [HttpPost]
    public async Task<ActionResult<UnidadMedidaDto>> Create(UnidadMedidaCreateDto dto)
    {
        var unidad = new UnidadMedida { Nombre = dto.Nombre, Abreviatura = dto.Abreviatura };
        db.UnidadesMedida.Add(unidad);
        await db.SaveChangesAsync();
        return Ok(new UnidadMedidaDto(unidad.UnidadMedidaId, unidad.Nombre, unidad.Abreviatura));
    }
}
