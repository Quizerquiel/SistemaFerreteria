namespace FerreteriaApi.Modules.Cotizaciones;

public record CotizacionListDto(
    int CotizacionId,
    string Cliente,
    DateTime FechaCotizacion,
    DateOnly? FechaVencimiento,
    string Estado,
    decimal Total
);

public record DetalleCotizacionDto(int ProductoId, string Producto, decimal Cantidad, decimal PrecioUnitario, decimal Subtotal);

public record CotizacionDetailDto(
    int CotizacionId,
    int? ClienteId,
    string Cliente,
    int SucursalId,
    string? NombreContacto,
    DateTime FechaCotizacion,
    DateOnly? FechaVencimiento,
    string Estado,
    decimal Total,
    List<DetalleCotizacionDto> Detalle
);

public record DetalleCotizacionItemDto(int ProductoId, decimal Cantidad, decimal PrecioUnitario);

public record CotizacionCreateDto(
    int? ClienteId,
    int SucursalId,
    string? NombreContacto,
    DateOnly? FechaVencimiento,
    List<DetalleCotizacionItemDto> Detalle
);

public record CotizacionEstadoUpdateDto(string Estado);
