using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class DetalleDevolucionVenta
{
    public int DetalleDevolucionVentaId { get; set; }

    public int DevolucionVentaId { get; set; }

    public int DetalleVentaId { get; set; }

    public int ProductoId { get; set; }

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal? Subtotal { get; set; }

    public virtual DetalleVenta DetalleVenta { get; set; } = null!;

    public virtual DevolucionVenta DevolucionVenta { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;
}
