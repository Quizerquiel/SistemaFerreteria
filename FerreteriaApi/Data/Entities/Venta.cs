using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class Venta
{
    public int VentaId { get; set; }

    public int SucursalId { get; set; }

    public int? ClienteId { get; set; }

    public int UsuarioId { get; set; }

    public int? CotizacionId { get; set; }

    public string TipoPago { get; set; } = null!;

    public string? NumeroComprobante { get; set; }

    public DateTime FechaVenta { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Descuento { get; set; }

    public decimal? Total { get; set; }

    public string Estado { get; set; } = null!;

    public virtual Cliente? Cliente { get; set; }

    public virtual Cotizacion? Cotizacion { get; set; }

    public virtual ICollection<DetalleVenta> DetalleVenta { get; set; } = new List<DetalleVenta>();

    public virtual ICollection<DevolucionVenta> DevolucionesVenta { get; set; } = new List<DevolucionVenta>();

    public virtual ICollection<PagoVenta> PagosVenta { get; set; } = new List<PagoVenta>();

    public virtual Sucursal Sucursal { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
