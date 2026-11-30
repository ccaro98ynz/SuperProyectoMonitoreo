export interface DetalleOrdenRecepcion {
    idPedido: number;
    idDetalleOrden: number;
    componente: string;
    cantidadOrdenada: number;
    precioUnitario: number;
    cantidadRecibidaAcumulada: number;
}
export interface DetalleRecibido {
    idDetalleOrden: number;
    cantidadRecibida: number;
    cantidadMerma: number;
    cantidadRechazada: number;
    numeroBatch: string;
    observaciones: string;
}

export interface CantidadesReales {
    observaciones: string;
    componentes: DetalleRecibido[];
}

export interface RespuestaRecepcion {
    idRecepcion: number;
    mensaje: string;
}