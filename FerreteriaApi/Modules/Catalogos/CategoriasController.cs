using FerreteriaApi.Data;
using FerreteriaApi.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FerreteriaApi.Modules.Catalogos;

public record CategoriaDto(int CategoriaId, string Nombre, string? Descripcion);
public record CategoriaCreateDto(string Nombre, string? Descripcion);

[ApiController]
[Route("api/[controller]")]
public class CategoriasController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CategoriaDto>>> GetAll()
        => Ok(await db.Categorias
            .OrderBy(c => c.Nombre)
            .Select(c => new CategoriaDto(c.CategoriaId, c.Nombre, c.Descripcion))
            .ToListAsync());

    [HttpPost]
    public async Task<ActionResult<CategoriaDto>> Create(CategoriaCreateDto dto)
    {
        var categoria = new Categoria { Nombre = dto.Nombre, Descripcion = dto.Descripcion };
        db.Categorias.Add(categoria);
        await db.SaveChangesAsync();
        return Ok(new CategoriaDto(categoria.CategoriaId, categoria.Nombre, categoria.Descripcion));
    }
}
