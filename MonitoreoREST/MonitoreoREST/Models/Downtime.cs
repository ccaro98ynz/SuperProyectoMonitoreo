using System;
using System.Collections.Generic;

namespace MonitoreoREST.Models;

public partial class Downtime
{
    public int IdDowntime { get; set; }

    public int IdMaquina { get; set; }

    public int IdCausaDowntime { get; set; }

    public DateTime HoraInicio { get; set; }

    public DateTime HoraFin { get; set; }

    public string? Observaciones { get; set; }

    public DateTime FechaRegistro { get; set; }

    public virtual CausasDowntime IdCausaDowntimeNavigation { get; set; } = null!;

    public virtual Maquina IdMaquinaNavigation { get; set; } = null!;
}
