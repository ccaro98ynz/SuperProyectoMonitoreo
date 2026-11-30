namespace MonitoreoREST.Models.Dtos.Orders
{
    public class ContenidoPedidoRespuesta
    {
        public int IdPedido { get; set; }
        public int IdDetalleOrden { get; set; }
        public string? Componente { get; set; }
        public int CantidadOrdenada { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}
