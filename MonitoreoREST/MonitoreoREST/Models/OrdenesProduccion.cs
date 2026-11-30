using System;
using System.Collections.Generic;

namespace MonitoreoREST.Models;

public partial class OrdenesProduccion
{
    public int IdOrdenProduccion { get; set; }

    public string Folio { get; set; } = null!;

    public int IdProducto { get; set; }

    public int IdLineaProduccion { get; set; }

    public int CantidadPlaneada { get; set; }

    public int CantidadProducida { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public string Estado { get; set; } = null!;

    public virtual LineasProduccion IdLineaProduccionNavigation { get; set; } = null!;

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual ICollection<Scrap> Scraps { get; set; } = new List<Scrap>();
}
