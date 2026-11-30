
import { useEffect, useState } from 'react';
import { fetchOrdenesPendientes, fetchOrdenById, fetchContenidoOrden } from '../../services/ordenes';
import type { ConsultarOrden, ContenidoPedidoConsulta } from '../../types/ordenesDtos';

interface Props {
    recargar: number;
}

const OrdenesPendientes = ({ recargar }: Props) => {
    const [ordenes, setOrdenes] = useState<ConsultarOrden[]>([]);
    const [contenido, setContenido] = useState<ContenidoPedidoConsulta[]>([]);
    const [seleccionada, setSeleccionada] = useState<ConsultarOrden | null>(null);
    const [error, setError] = useState('');

    useEffect(() => {
        fetchOrdenesPendientes()
            .then(setOrdenes)
            .catch(e => setError(String(e)));
    }, [recargar]);

    const consultar = async (id: number) => {
    try {
        const [orden, detalles] = await Promise.all([
            fetchOrdenById(id),
            fetchContenidoOrden(id)
        ]);

        setSeleccionada(orden);
        setContenido(detalles);
    } catch (error) {
        console.error(error);
    }
};

    return (
        <section>
            <h2>Órdenes pendientes</h2>

            {error && <p>{error}</p>}

            <table border={1}>
                <thead>
                    <tr>
                        <th>ID</th>
                        <th>Folio</th>
                        <th>Proveedor</th>
                        <th>Acción</th>
                    </tr>
                </thead>

                <tbody>
                    {ordenes.map(o => (
                        <tr key={o.idOrden}>
                            <td>{o.idOrden}</td>
                            <td>{o.folioOrden}</td>
                            <td>{o.proveedor}</td>
                            <td>
                                <button onClick={() => consultar(o.idOrden)}>
                                    Consultar
                                </button>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>

            {seleccionada && (
                <div>
                    <h3>Orden seleccionada</h3>
                    <p>ID: {seleccionada.idOrden}</p>
                    <p>Folio: {seleccionada.folioOrden}</p>
                    <p>Proveedor: {seleccionada.proveedor}</p>
                   <h4>Contenido</h4>
<ul>
    {contenido.map((item, index) => (
        <li key={index}>
            {item.componente} — {item.cantidadOrdenada} x ${item.precioUnitario.toFixed(2)}
            {' = '}${(item.cantidadOrdenada * item.precioUnitario).toFixed(2)}
        </li>
    ))}
</ul>
                </div>
            )}
        </section>
    );
};

export default OrdenesPendientes;
