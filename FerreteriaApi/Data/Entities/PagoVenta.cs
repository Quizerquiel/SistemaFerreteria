using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class PagoVenta
{
    public int PagoVentaId { get; set; }

    public int VentaId { get; set; }

    public int UsuarioId { get; set; }

    public decimal Monto { get; set; }

    public string FormaPago { get; set; } = null!;

    public DateTime FechaPago { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;

    public virtual Venta Venta { get; set; } = null!;
}
