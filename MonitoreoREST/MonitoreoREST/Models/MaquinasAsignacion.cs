using System;
using System.Collections.Generic;

namespace MonitoreoREST.Models;

public partial class MaquinasAsignacion
{
    public int IdMaquinaAsignacion { get; set; }

    public int IdMaquina { get; set; }

    public int IdEmpleadoAsignado { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public virtual Employee IdEmpleadoAsignadoNavigation { get; set; } = null!;

    public virtual Maquina IdMaquinaNavigation { get; set; } = null!;
}
