using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class Compra
{
    public int CompraId { get; set; }

    public int ProveedorId { get; set; }

    public int SucursalId { get; set; }

    public int UsuarioId { get; set; }

    public string? NumeroFactura { get; set; }

    public DateTime FechaCompra { get; set; }

    public decimal Total { get; set; }

    public string Estado { get; set; } = null!;

    public virtual ICollection<DetalleCompra> DetalleCompras { get; set; } = new List<DetalleCompra>();

    public virtual Proveedor Proveedor { get; set; } = null!;

    public virtual Sucursal Sucursal { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
