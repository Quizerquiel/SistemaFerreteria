using Microsoft.AspNetCore.Mvc;

namespace FerreteriaApi.Modules.Asistencia;

[ApiController]
[Route("api/[controller]")]
public class AsistenciaController(IAsistenciaService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AsistenciaDto>>> GetAll([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
        => Ok(await service.GetAllAsync(desde, hasta));

    [HttpPost]
    public async Task<ActionResult<AsistenciaDto>> Registrar(AsistenciaCreateDto dto)
        => Ok(await service.RegistrarAsync(dto));
}
