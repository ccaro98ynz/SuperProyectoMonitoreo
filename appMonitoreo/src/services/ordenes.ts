import { apiRequest } from './apiRequest';
import type { Proveedor, ComponentesVenta, NuevoPedido, ConsultarOrden, ContenidoPedidoConsulta} from '../types/ordenesDtos';

const url = '/orders';

export const fetchProveedores = () =>
    apiRequest<Proveedor[]>(`${url}/proveedores`);

export const fetchComponentesProveedor = (id: number) =>
    apiRequest<ComponentesVenta[]>(`${url}/componentes/proveedor/${id}`);

export const realizarPedido = (pedido: NuevoPedido) =>
    apiRequest<{ idOrdenCompra: number; folioOrden: string }>(`${url}/realizar-pedido`, {
        method: 'POST',
        body: JSON.stringify(pedido)
    });
    export const fetchOrdenesPendientes = () =>
    apiRequest<ConsultarOrden[]>(`${url}/consultar-ordenes`);
    
export const fetchOrdenById = (id: number) =>
    apiRequest<ConsultarOrden>(`${url}/consultar/${id}/orden`);

export const fetchContenidoOrden = (id: number) =>
    apiRequest<ContenidoPedidoConsulta[]>(`${url}/consultar/${id}/orden`);