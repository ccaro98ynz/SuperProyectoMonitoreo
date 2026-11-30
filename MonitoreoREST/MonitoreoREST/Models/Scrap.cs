using System;
using System.Collections.Generic;

namespace MonitoreoREST.Models;

public partial class Scrap
{
    public int IdScrap { get; set; }

    public int IdOrdenProduccion { get; set; }

    public int IdMaquina { get; set; }

    public int IdMotivoScrap { get; set; }

    public int Cantidad { get; set; }

    public string? Observaciones { get; set; }

    public DateTime FechaRegistro { get; set; }

    public virtual Maquina IdMaquinaNavigation { get; set; } = null!;

    public virtual MotivosScrap IdMotivoScrapNavigation { get; set; } = null!;

    public virtual OrdenesProduccion IdOrdenProduccionNavigation { get; set; } = null!;
}
