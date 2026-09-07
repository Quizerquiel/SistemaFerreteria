using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class MovimientosInventario
{
    public int MovimientoId { get; set; }

    public int ProductoId { get; set; }

    public int SucursalId { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public string? Motivo { get; set; }

    public string? ReferenciaTipo { get; set; }

    public int? ReferenciaId { get; set; }

    public int UsuarioId { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public virtual Producto Producto { get; set; } = null!;

    public virtual Sucursal Sucursal { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
