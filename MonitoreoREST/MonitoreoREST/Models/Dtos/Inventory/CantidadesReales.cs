namespace MonitoreoREST.Models.Dtos.Inventory
{
    public class CantidadesReales
    {
        public string? Observaciones { get; set; }
        public List<DetalleRecibido> Componentes { get; set; } = new();
    }

    public class DetalleRecibido
    {
        public int IdDetalleOrden { get; set; }
        public decimal CantidadRecibida { get; set; }
        public decimal CantidadMerma { get; set; }
        public decimal CantidadRechazada { get; set; }
        public string? NumeroBatch { get; set; }
        public string? Observaciones { get; set; }
    }
}