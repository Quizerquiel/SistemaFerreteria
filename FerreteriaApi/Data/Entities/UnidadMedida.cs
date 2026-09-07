using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class UnidadMedida
{
    public int UnidadMedidaId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Abreviatura { get; set; } = null!;

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
