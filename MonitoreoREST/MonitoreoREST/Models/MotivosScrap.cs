using System;
using System.Collections.Generic;

namespace MonitoreoREST.Models;

public partial class MotivosScrap
{
    public int IdMotivoScrap { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Scrap> Scraps { get; set; } = new List<Scrap>();
}
