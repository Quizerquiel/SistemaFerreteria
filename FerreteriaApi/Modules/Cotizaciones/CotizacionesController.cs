using Microsoft.AspNetCore.Mvc;

namespace FerreteriaApi.Modules.Cotizaciones;

[ApiController]
[Route("api/[controller]")]
public class CotizacionesController(ICotizacionService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CotizacionListDto>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CotizacionDetailDto>> GetById(int id)
    {
        var cotizacion = await service.GetByIdAsync(id);
        return cotizacion is null ? NotFound() : Ok(cotizacion);
    }

    [HttpPost]
    public async Task<ActionResult<CotizacionDetailDto>> Create(CotizacionCreateDto dto)
    {
        var creada = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = creada.CotizacionId }, creada);
    }

    [HttpPut("{id:int}/estado")]
    public async Task<IActionResult> ActualizarEstado(int id, CotizacionEstadoUpdateDto dto)
        => await service.ActualizarEstadoAsync(id, dto) ? NoContent() : NotFound();

    [HttpPost("{id:int}/convertir-en-venta")]
    public async Task<IActionResult> ConvertirEnVenta(int id, ConvertirEnVentaDto dto)
    {
        var venta = await service.ConvertirEnVentaAsync(id, dto);
        return venta is null
            ? BadRequest("No se pudo convertir: la cotizacion no existe, esta rechazada/vencida o no tiene detalle.")
            : Ok(venta);
    }
}
