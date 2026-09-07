using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class Cliente
{
    public int ClienteId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Documento { get; set; }

    public string? Telefono { get; set; }

    public string? Direccion { get; set; }

    public string TipoCliente { get; set; } = null!;

    public decimal LimiteCredito { get; set; }

    public decimal SaldoPendiente { get; set; }

    public DateTime FechaRegistro { get; set; }

    public virtual ICollection<Cotizacion> Cotizaciones { get; set; } = new List<Cotizacion>();

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
