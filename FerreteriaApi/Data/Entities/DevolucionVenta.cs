using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class DevolucionVenta
{
    public int DevolucionVentaId { get; set; }

    public int VentaId { get; set; }

    public int UsuarioId { get; set; }

    public string? Motivo { get; set; }

    public DateTime FechaDevolucion { get; set; }

    public decimal Total { get; set; }

    public virtual ICollection<DetalleDevolucionVenta> DetalleDevolucionVenta { get; set; } = new List<DetalleDevolucionVenta>();

    public virtual Usuario Usuario { get; set; } = null!;

    public virtual Venta Venta { get; set; } = null!;
}
