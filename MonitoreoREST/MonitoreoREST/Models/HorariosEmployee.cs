using System;
using System.Collections.Generic;

namespace MonitoreoREST.Models;

public partial class HorariosEmployee
{
    public int IdHorario { get; set; }

    public int IdTurno { get; set; }

    public int IdEmpleado { get; set; }

    public bool? Activo { get; set; }

    public DateOnly Fecha { get; set; }

    public virtual Asistencia? Asistencia { get; set; }

    public virtual Employee IdEmpleadoNavigation { get; set; } = null!;

    public virtual Turno IdTurnoNavigation { get; set; } = null!;
}
