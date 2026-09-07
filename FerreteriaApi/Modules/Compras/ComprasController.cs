using Microsoft.AspNetCore.Mvc;

namespace FerreteriaApi.Modules.Compras;

[ApiController]
[Route("api/[controller]")]
public class ComprasController(ICompraService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CompraListDto>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CompraDetailDto>> GetById(int id)
    {
        var compra = await service.GetByIdAsync(id);
        return compra is null ? NotFound() : Ok(compra);
    }

    [HttpPost]
    public async Task<ActionResult<CompraDetailDto>> Create(CompraCreateDto dto)
    {
        var creada = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = creada.CompraId }, creada);
    }
}
