using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class Usuario
{
    public int UsuarioId { get; set; }

    public string NombreCompleto { get; set; } = null!;

    public string NombreUsuario { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int RolId { get; set; }

    public int? SucursalId { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<Asistencia> Asistencia { get; set; } = new List<Asistencia>();

    public virtual ICollection<CierresCaja> CierresCajas { get; set; } = new List<CierresCaja>();

    public virtual ICollection<Compra> Compras { get; set; } = new List<Compra>();

    public virtual ICollection<Cotizacion> Cotizaciones { get; set; } = new List<Cotizacion>();

    public virtual ICollection<DevolucionVenta> DevolucionesVenta { get; set; } = new List<DevolucionVenta>();

    public virtual ICollection<MovimientosInventario> MovimientosInventarios { get; set; } = new List<MovimientosInventario>();

    public virtual ICollection<PagoVenta> PagosVenta { get; set; } = new List<PagoVenta>();

    public virtual Role Rol { get; set; } = null!;

    public virtual Sucursal? Sucursal { get; set; }

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
