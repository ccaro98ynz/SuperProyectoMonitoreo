using System;
using System.Collections.Generic;

namespace MonitoreoREST.Models;

public partial class LineasProduccion
{
    public int IdLinea { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Maquina> Maquinas { get; set; } = new List<Maquina>();

    public virtual ICollection<OrdenesProduccion> OrdenesProduccions { get; set; } = new List<OrdenesProduccion>();
}
