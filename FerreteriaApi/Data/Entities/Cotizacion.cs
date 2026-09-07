using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class Cotizacion
{
    public int CotizacionId { get; set; }

    public int? ClienteId { get; set; }

    public int SucursalId { get; set; }

    public int UsuarioId { get; set; }

    public string? NombreContacto { get; set; }

    public DateTime FechaCotizacion { get; set; }

    public DateOnly? FechaVencimiento { get; set; }

    public string Estado { get; set; } = null!;

    public decimal Total { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual ICollection<DetalleCotizacion> DetalleCotizaciones { get; set; } = new List<DetalleCotizacion>();

    public virtual Sucursal Sucursal { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
