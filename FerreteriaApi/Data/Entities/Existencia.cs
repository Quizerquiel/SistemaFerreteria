using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class Existencia
{
    public int ExistenciaId { get; set; }

    public int ProductoId { get; set; }

    public int SucursalId { get; set; }

    public decimal CantidadActual { get; set; }

    public string? Ubicacion { get; set; }

    public virtual Producto Producto { get; set; } = null!;

    public virtual Sucursal Sucursal { get; set; } = null!;
}
