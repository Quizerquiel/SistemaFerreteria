using FerreteriaApi.Data;
using FerreteriaApi.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FerreteriaApi.Modules.Catalogos;

public record SucursalDto(int SucursalId, string Nombre, string? Direccion, string? Telefono, bool Activo);
public record SucursalCreateDto(string Nombre, string? Direccion, string? Telefono);

[ApiController]
[Route("api/[controller]")]
public class SucursalesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<SucursalDto>>> GetAll()
        => Ok(await db.Sucursales
            .OrderBy(s => s.Nombre)
            .Select(s => new SucursalDto(s.SucursalId, s.Nombre, s.Direccion, s.Telefono, s.Activo))
            .ToListAsync());

    [HttpPost]
    public async Task<ActionResult<SucursalDto>> Create(SucursalCreateDto dto)
    {
        var sucursal = new Sucursal { Nombre = dto.Nombre, Direccion = dto.Direccion, Telefono = dto.Telefono, Activo = true };
        db.Sucursales.Add(sucursal);
        await db.SaveChangesAsync();
        return Ok(new SucursalDto(sucursal.SucursalId, sucursal.Nombre, sucursal.Direccion, sucursal.Telefono, sucursal.Activo));
    }
}
