using Microsoft.AspNetCore.Mvc;

namespace FerreteriaApi.Modules.Clientes;

[ApiController]
[Route("api/[controller]")]
public class ClientesController(IClienteService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ClienteListDto>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteDetailDto>> GetById(int id)
    {
        var cliente = await service.GetByIdAsync(id);
        return cliente is null ? NotFound() : Ok(cliente);
    }

    [HttpGet("{id:int}/estado-cuenta")]
    public async Task<ActionResult<EstadoCuentaDto>> GetEstadoCuenta(int id)
    {
        var estado = await service.GetEstadoCuentaAsync(id);
        return estado is null ? NotFound() : Ok(estado);
    }

    [HttpPost]
    public async Task<ActionResult<ClienteDetailDto>> Create(ClienteCreateDto dto)
    {
        var creado = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = creado.ClienteId }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ClienteUpdateDto dto)
        => await service.UpdateAsync(id, dto) ? NoContent() : NotFound();
}
