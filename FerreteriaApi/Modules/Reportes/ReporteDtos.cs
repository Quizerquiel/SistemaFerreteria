namespace FerreteriaApi.Modules.Reportes;

public record VentasPorDiaDto(DateOnly Fecha, int CantidadVentas, decimal Total);

public record VentasPorRangoDto(decimal TotalVentas, int CantidadVentas, decimal TicketPromedio, List<VentasPorDiaDto> PorDia);

public record ProductoMasVendidoDto(int ProductoId, string Sku, string Nombre, decimal CantidadVendida, decimal TotalVendido);

public record ProductoStockBajoDto(int ProductoId, string Sku, string Nombre, decimal StockActual, decimal StockMinimo);

public record CuentaPorCobrarDto(int ClienteId, string Cliente, decimal LimiteCredito, decimal SaldoPendiente);

public record CompraPorProveedorDto(int ProveedorId, string Proveedor, int CantidadCompras, decimal TotalComprado);

public record UtilidadEstimadaDto(decimal TotalVentas, decimal CostoEstimado, decimal UtilidadEstimada);
