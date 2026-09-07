using Microsoft.AspNetCore.Mvc;

namespace FerreteriaApi.Modules.Proveedores;

[ApiController]
[Route("api/[controller]")]
public class ProveedoresController(IProveedorService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProveedorDto>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProveedorDto>> GetById(int id)
    {
        var proveedor = await service.GetByIdAsync(id);
        return proveedor is null ? NotFound() : Ok(proveedor);
    }

    [HttpPost]
    public async Task<ActionResult<ProveedorDto>> Create(ProveedorCreateDto dto)
    {
        var creado = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = creado.ProveedorId }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProveedorUpdateDto dto)
        => await service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id)
        => await service.DesactivarAsync(id) ? NoContent() : NotFound();
}
