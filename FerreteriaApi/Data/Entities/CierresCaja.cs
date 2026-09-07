using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class CierresCaja
{
    public int CierreCajaId { get; set; }

    public int SucursalId { get; set; }

    public int UsuarioId { get; set; }

    public DateTime FechaApertura { get; set; }

    public DateTime? FechaCierre { get; set; }

    public decimal MontoInicial { get; set; }

    public decimal? MontoFinalSistema { get; set; }

    public decimal? MontoFinalContado { get; set; }

    public decimal? Diferencia { get; set; }

    public string? Observaciones { get; set; }

    public virtual Sucursal Sucursal { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
