namespace FerreteriaApi.Modules.Productos;

public record ProductoListDto(
    int ProductoId,
    string Sku,
    string? CodigoBarras,
    string Nombre,
    string Categoria,
    string? Marca,
    string UnidadMedida,
    decimal PrecioVenta,
    decimal StockActual,
    decimal StockMinimo,
    bool Activo
);

public record ProductoDetailDto(
    int ProductoId,
    string Sku,
    string? CodigoBarras,
    string Nombre,
    string? Descripcion,
    int CategoriaId,
    string Categoria,
    int? MarcaId,
    string? Marca,
    int UnidadMedidaId,
    string UnidadMedida,
    decimal PrecioCompra,
    decimal PrecioVenta,
    decimal? PrecioMayoreo,
    decimal? CantidadMayoreo,
    decimal StockMinimo,
    decimal StockActual,
    bool Activo
);

public record ProductoCreateDto(
    string Sku,
    string? CodigoBarras,
    string Nombre,
    string? Descripcion,
    int CategoriaId,
    int? MarcaId,
    int UnidadMedidaId,
    decimal PrecioCompra,
    decimal PrecioVenta,
    decimal? PrecioMayoreo,
    decimal? CantidadMayoreo,
    decimal StockMinimo
);

public record ProductoUpdateDto(
    string Sku,
    string? CodigoBarras,
    string Nombre,
    string? Descripcion,
    int CategoriaId,
    int? MarcaId,
    int UnidadMedidaId,
    decimal PrecioCompra,
    decimal PrecioVenta,
    decimal? PrecioMayoreo,
    decimal? CantidadMayoreo,
    decimal StockMinimo,
    bool Activo
);

public record ProductoBusquedaDto(
    int ProductoId,
    string Sku,
    string? CodigoBarras,
    string Nombre,
    decimal PrecioVenta,
    decimal? PrecioMayoreo,
    decimal? CantidadMayoreo,
    decimal StockActual
);
