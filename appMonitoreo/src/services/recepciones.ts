import { apiRequest } from './apiRequest';
import type {
    CantidadesReales,
    DetalleOrdenRecepcion,
    RespuestaRecepcion
} from '../types/recepcionesDtos';

export const fetchDetallesRecepcion = (id: number) =>
    apiRequest<DetalleOrdenRecepcion[]>(`/orders/consultar/${id}/orden`);

export const registrarRecepcion = (id: number, data: CantidadesReales) =>
    apiRequest<RespuestaRecepcion>(`/inventory/validar/${id}`, {
        method: 'POST',
        body: JSON.stringify(data)
    });