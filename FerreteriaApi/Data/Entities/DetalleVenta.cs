using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class DetalleVenta
{
    public int DetalleVentaId { get; set; }

    public int VentaId { get; set; }

    public int ProductoId { get; set; }

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal? Subtotal { get; set; }

    public virtual ICollection<DetalleDevolucionVenta> DetalleDevolucionVenta { get; set; } = new List<DetalleDevolucionVenta>();

    public virtual Producto Producto { get; set; } = null!;

    public virtual Venta Venta { get; set; } = null!;
}
