using FerreteriaApi.Data;
using FerreteriaApi.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FerreteriaApi.Modules.Catalogos;

public record MarcaDto(int MarcaId, string Nombre);
public record MarcaCreateDto(string Nombre);

[ApiController]
[Route("api/[controller]")]
public class MarcasController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<MarcaDto>>> GetAll()
        => Ok(await db.Marcas.OrderBy(m => m.Nombre).Select(m => new MarcaDto(m.MarcaId, m.Nombre)).ToListAsync());

    [HttpPost]
    public async Task<ActionResult<MarcaDto>> Create(MarcaCreateDto dto)
    {
        var marca = new Marca { Nombre = dto.Nombre };
        db.Marcas.Add(marca);
        await db.SaveChangesAsync();
        return Ok(new MarcaDto(marca.MarcaId, marca.Nombre));
    }
}
