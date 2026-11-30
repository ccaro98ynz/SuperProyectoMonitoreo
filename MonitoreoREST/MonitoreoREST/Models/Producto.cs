using System;
using System.Collections.Generic;

namespace MonitoreoREST.Models;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal PrecioVenta { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<OrdenesProduccion> OrdenesProduccions { get; set; } = new List<OrdenesProduccion>();

    public virtual ICollection<ProductosComponente> ProductosComponentes { get; set; } = new List<ProductosComponente>();
}
