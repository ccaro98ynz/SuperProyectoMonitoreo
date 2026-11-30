using System;
using System.Collections.Generic;

namespace MonitoreoREST.Models;

public partial class Maquina
{
    public int IdMaquina { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool? Activo { get; set; }

    public int? IdLinea { get; set; }

    public virtual ICollection<Downtime> Downtimes { get; set; } = new List<Downtime>();

    public virtual LineasProduccion? IdLineaNavigation { get; set; }

    public virtual ICollection<MaquinasAsignacion> MaquinasAsignacions { get; set; } = new List<MaquinasAsignacion>();

    public virtual ICollection<Scrap> Scraps { get; set; } = new List<Scrap>();
}
