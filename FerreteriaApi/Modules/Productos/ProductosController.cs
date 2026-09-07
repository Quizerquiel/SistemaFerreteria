using Microsoft.AspNetCore.Mvc;

namespace FerreteriaApi.Modules.Productos;

[ApiController]
[Route("api/[controller]")]
public class ProductosController(IProductoService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProductoListDto>>> GetAll()
        => Ok(await service.GetAllAsync());

    [HttpGet("buscar")]
    public async Task<ActionResult<List<ProductoBusquedaDto>>> Buscar([FromQuery] string texto, [FromQuery] int sucursalId = 1)
        => Ok(await service.BuscarAsync(texto, sucursalId));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductoDetailDto>> GetById(int id)
    {
        var producto = await service.GetByIdAsync(id);
        return producto is null ? NotFound() : Ok(producto);
    }

    [HttpPost]
    public async Task<ActionResult<ProductoDetailDto>> Create(ProductoCreateDto dto)
    {
        var creado = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = creado.ProductoId }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductoUpdateDto dto)
    {
        var actualizado = await service.UpdateAsync(id, dto);
        return actualizado ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id)
    {
        var desactivado = await service.DesactivarAsync(id);
        return desactivado ? NoContent() : NotFound();
    }
}
