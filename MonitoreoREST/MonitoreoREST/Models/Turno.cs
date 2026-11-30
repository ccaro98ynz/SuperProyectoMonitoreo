using System;
using System.Collections.Generic;

namespace MonitoreoREST.Models;

public partial class Turno
{
    public int IdTurno { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool? Activo { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }

    public virtual ICollection<HorariosEmployee> HorariosEmployees { get; set; } = new List<HorariosEmployee>();
}
