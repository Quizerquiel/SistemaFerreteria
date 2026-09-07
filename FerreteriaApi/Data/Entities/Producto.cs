using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class Producto
{
    public int ProductoId { get; set; }

    public string Sku { get; set; } = null!;

    public string? CodigoBarras { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int CategoriaId { get; set; }

    public int? MarcaId { get; set; }

    public int UnidadMedidaId { get; set; }

    public decimal PrecioCompra { get; set; }

    public decimal PrecioVenta { get; set; }

    public decimal? PrecioMayoreo { get; set; }

    public decimal? CantidadMayoreo { get; set; }

    public decimal StockMinimo { get; set; }

    public bool Activo { get; set; }

    public virtual Categoria Categoria { get; set; } = null!;

    public virtual ICollection<DetalleCompra> DetalleCompras { get; set; } = new List<DetalleCompra>();

    public virtual ICollection<DetalleCotizacion> DetalleCotizaciones { get; set; } = new List<DetalleCotizacion>();

    public virtual ICollection<DetalleDevolucionVenta> DetalleDevolucionVenta { get; set; } = new List<DetalleDevolucionVenta>();

    public virtual ICollection<DetalleVenta> DetalleVenta { get; set; } = new List<DetalleVenta>();

    public virtual ICollection<Existencia> Existencia { get; set; } = new List<Existencia>();

    public virtual Marca? Marca { get; set; }

    public virtual ICollection<MovimientosInventario> MovimientosInventarios { get; set; } = new List<MovimientosInventario>();

    public virtual UnidadMedida UnidadMedida { get; set; } = null!;
}
