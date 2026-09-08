namespace FerreteriaApi.Modules.Ventas;

public record VentaListDto(
    int VentaId,
    string? Cliente,
    string Sucursal,
    string TipoPago,
    string? NumeroComprobante,
    DateTime FechaVenta,
    decimal Total,
    string Estado
);

public record DetalleVentaDto(int DetalleVentaId, int ProductoId, string Producto, decimal Cantidad, decimal PrecioUnitario, decimal Subtotal, decimal CantidadDevuelta);

public record PagoVentaDto(int PagoVentaId, decimal Monto, string FormaPago, DateTime FechaPago);

public record VentaDetailDto(
    int VentaId,
    int? ClienteId,
    string? Cliente,
    int SucursalId,
    string Sucursal,
    string TipoPago,
    string? NumeroComprobante,
    DateTime FechaVenta,
    decimal Subtotal,
    decimal Descuento,
    decimal Total,
    string Estado,
    List<DetalleVentaDto> Detalle,
    List<PagoVentaDto> Pagos
);

public record DetalleVentaItemDto(int ProductoId, decimal Cantidad, decimal PrecioUnitario);

public record VentaCreateDto(
    int SucursalId,
    int? ClienteId,
    int? CotizacionId,
    string TipoPago,
    string? NumeroComprobante,
    decimal Descuento,
    List<DetalleVentaItemDto> Detalle
);

public record PagoVentaCreateDto(decimal Monto, string FormaPago);

public record DetalleDevolucionItemDto(int DetalleVentaId, decimal Cantidad);

public record DevolucionVentaCreateDto(string? Motivo, List<DetalleDevolucionItemDto> Detalle);
