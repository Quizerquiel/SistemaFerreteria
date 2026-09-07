using Microsoft.AspNetCore.Mvc;

namespace FerreteriaApi.Modules.Reportes;

[ApiController]
[Route("api/[controller]")]
public class ReportesController(IReporteService service) : ControllerBase
{
    [HttpGet("ventas")]
    public async Task<ActionResult<VentasPorRangoDto>> GetVentas([FromQuery] DateTime desde, [FromQuery] DateTime hasta)
        => Ok(await service.GetVentasPorRangoAsync(desde, hasta));

    [HttpGet("productos-mas-vendidos")]
    public async Task<ActionResult<List<ProductoMasVendidoDto>>> GetProductosMasVendidos([FromQuery] DateTime desde, [FromQuery] DateTime hasta, [FromQuery] int top = 10)
        => Ok(await service.GetProductosMasVendidosAsync(desde, hasta, top));

    [HttpGet("stock-bajo")]
    public async Task<ActionResult<List<ProductoStockBajoDto>>> GetStockBajo()
        => Ok(await service.GetProductosStockBajoAsync());

    [HttpGet("cuentas-por-cobrar")]
    public async Task<ActionResult<List<CuentaPorCobrarDto>>> GetCuentasPorCobrar()
        => Ok(await service.GetCuentasPorCobrarAsync());

    [HttpGet("compras-por-proveedor")]
    public async Task<ActionResult<List<CompraPorProveedorDto>>> GetComprasPorProveedor([FromQuery] DateTime desde, [FromQuery] DateTime hasta)
        => Ok(await service.GetComprasPorProveedorAsync(desde, hasta));

    [HttpGet("utilidad")]
    public async Task<ActionResult<UtilidadEstimadaDto>> GetUtilidad([FromQuery] DateTime desde, [FromQuery] DateTime hasta)
        => Ok(await service.GetUtilidadEstimadaAsync(desde, hasta));
}
