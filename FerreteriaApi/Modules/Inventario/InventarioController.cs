using Microsoft.AspNetCore.Mvc;

namespace FerreteriaApi.Modules.Inventario;

[ApiController]
[Route("api/[controller]")]
public class InventarioController(IInventarioService service) : ControllerBase
{
    [HttpGet("existencias")]
    public async Task<ActionResult<List<ExistenciaDto>>> GetExistencias([FromQuery] int? sucursalId)
        => Ok(await service.GetExistenciasAsync(sucursalId));

    [HttpGet("alertas")]
    public async Task<ActionResult<List<AlertaStockDto>>> GetAlertas([FromQuery] int? sucursalId)
        => Ok(await service.GetAlertasStockBajoAsync(sucursalId));

    [HttpGet("kardex/{productoId:int}")]
    public async Task<ActionResult<List<MovimientoInventarioDto>>> GetKardex(int productoId)
        => Ok(await service.GetKardexAsync(productoId));

    [HttpPost("ajustes")]
    public async Task<IActionResult> RegistrarAjuste(AjusteInventarioCreateDto dto)
        => await service.RegistrarAjusteAsync(dto) ? NoContent() : BadRequest("No se pudo registrar el ajuste: existencia inexistente o cantidad resultante negativa.");

    [HttpPost("mermas")]
    public async Task<IActionResult> RegistrarMerma(MermaCreateDto dto)
        => await service.RegistrarMermaAsync(dto) ? NoContent() : BadRequest("No se pudo registrar la merma: existencia insuficiente.");

    [HttpPost("traslados")]
    public async Task<IActionResult> RegistrarTraslado(TrasladoCreateDto dto)
        => await service.RegistrarTrasladoAsync(dto) ? NoContent() : BadRequest("No se pudo registrar el traslado: existencia insuficiente en la sucursal de origen.");
}
