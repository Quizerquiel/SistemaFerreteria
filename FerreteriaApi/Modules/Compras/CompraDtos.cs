namespace FerreteriaApi.Modules.Compras;

public record CompraListDto(
    int CompraId,
    string Proveedor,
    string Sucursal,
    string? NumeroFactura,
    DateTime FechaCompra,
    decimal Total,
    string Estado
);

public record DetalleCompraDto(int ProductoId, string Producto, decimal Cantidad, decimal CostoUnitario, decimal Subtotal);

public record CompraDetailDto(
    int CompraId,
    int ProveedorId,
    string Proveedor,
    int SucursalId,
    string Sucursal,
    string? NumeroFactura,
    DateTime FechaCompra,
    decimal Total,
    string Estado,
    List<DetalleCompraDto> Detalle
);

public record DetalleCompraItemDto(int ProductoId, decimal Cantidad, decimal CostoUnitario);

public record CompraCreateDto(int ProveedorId, int SucursalId, string? NumeroFactura, List<DetalleCompraItemDto> Detalle);
