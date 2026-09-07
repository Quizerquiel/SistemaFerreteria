using Microsoft.AspNetCore.Mvc;

namespace FerreteriaApi.Modules.Ventas;

[ApiController]
[Route("api/[controller]")]
public class VentasController(IVentaService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<VentaListDto>>> GetAll([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
        => Ok(await service.GetAllAsync(desde, hasta));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VentaDetailDto>> GetById(int id)
    {
        var venta = await service.GetByIdAsync(id);
        return venta is null ? NotFound() : Ok(venta);
    }

    [HttpPost]
    public async Task<ActionResult<VentaDetailDto>> Create(VentaCreateDto dto)
    {
        var creada = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = creada.VentaId }, creada);
    }

    [HttpPost("{id:int}/anular")]
    public async Task<IActionResult> Anular(int id)
        => await service.AnularAsync(id) ? NoContent() : BadRequest("No se pudo anular: la venta no existe, ya esta anulada o tiene abonos registrados.");

    [HttpPost("{id:int}/pagos")]
    public async Task<IActionResult> RegistrarPago(int id, PagoVentaCreateDto dto)
        => await service.RegistrarPagoAsync(id, dto) ? NoContent() : BadRequest("No se pudo registrar el pago: la venta no existe, no es al credito o esta anulada.");

    [HttpPost("{id:int}/devoluciones")]
    public async Task<IActionResult> RegistrarDevolucion(int id, DevolucionVentaCreateDto dto)
        => await service.RegistrarDevolucionAsync(id, dto) ? NoContent() : BadRequest("No se pudo registrar la devolucion.");
}
