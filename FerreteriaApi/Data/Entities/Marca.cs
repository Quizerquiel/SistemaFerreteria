using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class Marca
{
    public int MarcaId { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
