using System;
using System.Collections.Generic;

namespace MonitoreoREST.Models;

public partial class ProductosComponente
{
    public int IdProducto { get; set; }

    public int IdComponente { get; set; }

    public int CantidadRequerida { get; set; }

    public virtual Componente IdComponenteNavigation { get; set; } = null!;

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
