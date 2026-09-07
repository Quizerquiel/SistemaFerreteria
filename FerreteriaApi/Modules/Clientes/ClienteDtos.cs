namespace FerreteriaApi.Modules.Clientes;

public record ClienteListDto(
    int ClienteId,
    string Nombre,
    string? Documento,
    string? Telefono,
    string TipoCliente,
    decimal LimiteCredito,
    decimal SaldoPendiente
);

public record ClienteDetailDto(
    int ClienteId,
    string Nombre,
    string? Documento,
    string? Telefono,
    string? Direccion,
    string TipoCliente,
    decimal LimiteCredito,
    decimal SaldoPendiente,
    DateTime FechaRegistro
);

public record ClienteCreateDto(string Nombre, string? Documento, string? Telefono, string? Direccion, string TipoCliente, decimal LimiteCredito);

public record ClienteUpdateDto(string Nombre, string? Documento, string? Telefono, string? Direccion, string TipoCliente, decimal LimiteCredito);

public record VentaCreditoResumenDto(int VentaId, string? NumeroComprobante, DateTime FechaVenta, decimal Total, decimal SaldoVenta);

public record EstadoCuentaDto(int ClienteId, string Nombre, decimal LimiteCredito, decimal SaldoPendiente, List<VentaCreditoResumenDto> VentasConSaldo);
