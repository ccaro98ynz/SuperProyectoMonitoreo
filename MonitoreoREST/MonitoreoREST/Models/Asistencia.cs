using System;
using System.Collections.Generic;

namespace MonitoreoREST.Models;

public partial class Asistencia
{
    public int IdAsistencia { get; set; }

    public int IdHorario { get; set; }

    public DateTime? Entrada { get; set; }

    public DateTime? Salida { get; set; }

    public string? Observaciones { get; set; }

    public virtual HorariosEmployee IdHorarioNavigation { get; set; } = null!;
}
