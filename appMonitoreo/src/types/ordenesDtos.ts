export interface ComponentesVenta{
    ventaId: number;
    nombre: string;
    precio: number;
}
export interface ContenidoPedido{
    componenteId: number;
    cantidadOrdenada: number;
    precioUnitario: number;
}
export interface NuevoPedido{
    idProveedor: number;
    contenido: ContenidoPedido[];
}
export interface Proveedor{
    idProveedor: number;
    nombre: string
}
export interface ConsultarOrden {
    idOrden: number;
    folioOrden: string;
    proveedor: string;
    contenido: ContenidoPedido[];
}
export interface ContenidoPedidoConsulta{
    idPedido: number;
    componente: string;
    cantidadOrdenada: number;
    precioUnitario: number;
}