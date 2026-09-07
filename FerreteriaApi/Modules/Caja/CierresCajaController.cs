using Microsoft.AspNetCore.Mvc;

namespace FerreteriaApi.Modules.Caja;

[ApiController]
[Route("api/[controller]")]
public class CierresCajaController(ICierreCajaService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CierreCajaDto>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("abierto")]
    public async Task<ActionResult<CierreCajaDto>> GetAbierto([FromQuery] int sucursalId)
    {
        var abierto = await service.GetAbiertoAsync(sucursalId);
        return abierto is null ? NotFound() : Ok(abierto);
    }

    [HttpPost("apertura")]
    public async Task<ActionResult<CierreCajaDto>> Abrir(AperturaCajaCreateDto dto)
        => Ok(await service.AbrirTurnoAsync(dto));

    [HttpPost("{id:int}/cierre")]
    public async Task<ActionResult<CierreCajaDto>> Cerrar(int id, CierreCajaCreateDto dto)
    {
        var cerrado = await service.CerrarTurnoAsync(id, dto);
        return cerrado is null ? BadRequest("El turno no existe o ya fue cerrado.") : Ok(cerrado);
    }
}
