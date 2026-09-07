namespace FerreteriaApi.Modules.Caja;

public record CierreCajaDto(
    int CierreCajaId,
    int SucursalId,
    string Sucursal,
    DateTime FechaApertura,
    DateTime? FechaCierre,
    decimal MontoInicial,
    decimal? MontoFinalSistema,
    decimal? MontoFinalContado,
    decimal? Diferencia,
    string? Observaciones
);

public record AperturaCajaCreateDto(int SucursalId, decimal MontoInicial);

public record CierreCajaCreateDto(decimal MontoFinalContado, string? Observaciones);
