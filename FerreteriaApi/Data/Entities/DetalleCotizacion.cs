using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class DetalleCotizacion
{
    public int DetalleCotizacionId { get; set; }

    public int CotizacionId { get; set; }

    public int ProductoId { get; set; }

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal? Subtotal { get; set; }

    public virtual Cotizacion Cotizacion { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;
}
