using System;
using System.Collections.Generic;

namespace FerreteriaApi.Data.Entities;

public partial class Asistencia
{
    public int AsistenciaId { get; set; }

    public int UsuarioId { get; set; }

    public DateTime FechaHora { get; set; }

    public string TipoRegistro { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
