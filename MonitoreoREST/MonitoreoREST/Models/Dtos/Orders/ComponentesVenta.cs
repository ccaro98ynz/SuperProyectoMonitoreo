namespace MonitoreoREST.Models.Dtos.Orders
{
    public class ComponentesVenta
    {
        public int VentaId { get; set; }
        public string? Nombre { get; set; }
        public string? Proveedor { get; set; }
        public decimal? Precio { get; set; } 
    }
}
