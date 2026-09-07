using FerreteriaApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FerreteriaApi.Modules.Catalogos;

public record RolDto(int RolId, string Nombre);

[ApiController]
[Route("api/[controller]")]
public class RolesController(AppDbContext db) : ControllerBase
{
    // Catálogo fijo (Administrador, Cajero, Bodeguero, Vendedor) — solo lectura, se sembró con la base de datos.
    [HttpGet]
    public async Task<ActionResult<List<RolDto>>> GetAll()
        => Ok(await db.Roles.OrderBy(r => r.RolId).Select(r => new RolDto(r.RolId, r.Nombre)).ToListAsync());
}
