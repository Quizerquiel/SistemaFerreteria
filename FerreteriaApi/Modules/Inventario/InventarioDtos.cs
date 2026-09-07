namespace FerreteriaApi.Modules.Inventario;

public record ExistenciaDto(
    int ProductoId,
    string Sku,
    string Nombre,
    int SucursalId,
    string Sucursal,
    decimal CantidadActual,
    decimal StockMinimo,
    string? Ubicacion
);

public record AlertaStockDto(
    int ProductoId,
    string Sku,
    string Nombre,
    decimal StockActual,
    decimal StockMinimo
);

public record MovimientoInventarioDto(
    int MovimientoId,
    int ProductoId,
    string TipoMovimiento,
    decimal Cantidad,
    string? Motivo,
    string? ReferenciaTipo,
    int? ReferenciaId,
    string Usuario,
    DateTime FechaMovimiento
);

public record AjusteInventarioCreateDto(int ProductoId, int SucursalId, decimal Cantidad, string Motivo);

public record MermaCreateDto(int ProductoId, int SucursalId, decimal Cantidad, string Motivo);

public record TrasladoCreateDto(int ProductoId, int SucursalOrigenId, int SucursalDestinoId, decimal Cantidad, string? Motivo);
