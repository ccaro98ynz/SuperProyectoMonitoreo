
import { useEffect, useState } from 'react';
import { fetchOrdenesPendientes } from '../../services/ordenes';
import { fetchDetallesRecepcion, registrarRecepcion } from '../../services/recepciones';

import type { ConsultarOrden } from '../../types/ordenesDtos';
import type { DetalleOrdenRecepcion, DetalleRecibido } from '../../types/recepcionesDtos';
interface Props {
    onRecepcionConfirmada: () => void;
}

const RecepcionCard = ({ onRecepcionConfirmada }: Props) => {

    const [ordenes, setOrdenes] = useState<ConsultarOrden[]>([]);
    const [ordenId, setOrdenId] = useState(0);
    const [detalles, setDetalles] = useState<DetalleOrdenRecepcion[]>([]);
    const [cantidades, setCantidades] = useState<DetalleRecibido[]>([]);
    const [observaciones, setObservaciones] = useState('');
    const [mensaje, setMensaje] = useState('');
    const [cargando, setCargando] = useState(false);

    const cargarOrdenes = async () =>
        setOrdenes(await fetchOrdenesPendientes());

    useEffect(() => {
        cargarOrdenes().catch(e => setMensaje(String(e)));
    }, []);

    const seleccionarOrden = async (id: number) => {
        setOrdenId(id);
        setDetalles([]);
        setCantidades([]);
        setMensaje('');

        if (!id) return;

        try {
            const datos = await fetchDetallesRecepcion(id);
            setDetalles(datos);

            setCantidades(datos.map(d => ({
                idDetalleOrden: d.idDetalleOrden,
                cantidadRecibida: 0,
                cantidadMerma: 0,
                cantidadRechazada: 0,
                numeroBatch: '',
                observaciones: ''
            })));
        } catch (e) {
            setMensaje(String(e));
        }
    };

    const cambiarCantidad = (
        id: number,
        campo: keyof DetalleRecibido,
        valor: string
    ) => {
        setCantidades(prev => prev.map(c =>
            c.idDetalleOrden === id
                ? {
                    ...c,
                    [campo]: ['cantidadRecibida', 'cantidadMerma', 'cantidadRechazada'].includes(campo)
                        ? Number(valor) : valor
                }
                : c
        ));
    };

    const guardar = async () => {
        const recibidos = cantidades.filter(c => c.cantidadRecibida > 0);

        if (!ordenId || !recibidos.length)
            return setMensaje('Debes registrar al menos una cantidad recibida.');

        for (const c of recibidos) {
            const detalle = detalles.find(d => d.idDetalleOrden === c.idDetalleOrden);
            if (!detalle) return setMensaje('Detalle no encontrado.');

            const pendiente = detalle.cantidadOrdenada - detalle.cantidadRecibidaAcumulada;

            if (c.cantidadRecibida > pendiente ||
                c.cantidadMerma < 0 ||
                c.cantidadRechazada < 0 ||
                c.cantidadMerma + c.cantidadRechazada > c.cantidadRecibida)
                return setMensaje(`Cantidades inválidas en ${detalle.componente}.`);
        }

        setCargando(true);
        setMensaje('');

        try {
            const resultado = await registrarRecepcion(ordenId, {
                observaciones,
                componentes: recibidos
            });
            onRecepcionConfirmada();
            setOrdenId(0);
            setDetalles([]);
            setCantidades([]);
            setObservaciones('');
            await cargarOrdenes();
            setMensaje(resultado.mensaje);
            
        } catch (e) {
            setMensaje(String(e));
        } finally {
            setCargando(false);
        }
    };

    return (
        <section>
            <h2>Recepción de mercancía</h2>

            <label>Orden de compra: </label>
            <select
                value={ordenId}
                onChange={e => void seleccionarOrden(Number(e.target.value))}
                disabled={cargando}
            >
                <option value={0}>Seleccionar orden</option>
                {ordenes.map(o => (
                    <option key={o.idOrden} value={o.idOrden}>
                        {o.folioOrden} - {o.proveedor}
                    </option>
                ))}
            </select>

            {ordenId !== 0 && (
                <>
                    <h3>Validar componentes recibidos</h3>

                    <table border={1}>
                        <thead>
                            <tr>
                                <th>Componente</th>
                                <th>Ordenado</th>
                                <th>Recibido antes</th>
                                <th>Pendiente</th>
                                <th>Recibido ahora</th>
                                <th>Merma</th>
                                <th>Rechazado</th>
                                <th>Aceptado</th>
                                <th>Batch</th>
                            </tr>
                        </thead>

                        <tbody>
                            {detalles.map(d => {
                                const c = cantidades.find(x => x.idDetalleOrden === d.idDetalleOrden);
                                if (!c) return null;

                                const aceptada = c.cantidadRecibida - c.cantidadMerma - c.cantidadRechazada;

                                return (
                                    <tr key={d.idDetalleOrden}>
                                        <td>{d.componente}</td>
                                        <td>{d.cantidadOrdenada}</td>
                                        <td>{d.cantidadRecibidaAcumulada}</td>
                                        <td>{d.cantidadOrdenada - d.cantidadRecibidaAcumulada}</td>

                                        {(['cantidadRecibida', 'cantidadMerma', 'cantidadRechazada'] as const).map(campo => (
                                            <td key={campo}>
                                                <input
                                                    type="number"
                                                    min="0"
                                                    step="0.001"
                                                    value={c[campo]}
                                                    disabled={cargando}
                                                    onChange={e => cambiarCantidad(d.idDetalleOrden, campo, e.target.value)}
                                                />
                                            </td>
                                        ))}

                                        <td>{aceptada}</td>
                                        <td>
                                            <input
                                                value={c.numeroBatch}
                                                disabled={cargando}
                                                onChange={e => cambiarCantidad(d.idDetalleOrden, 'numeroBatch', e.target.value)}
                                            />
                                        </td>
                                    </tr>
                                );
                            })}
                        </tbody>
                    </table>

                    <p>
                        <label>Observaciones: </label>
                        <textarea
                            value={observaciones}
                            disabled={cargando}
                            onChange={e => setObservaciones(e.target.value)}
                        />
                    </p>

                    <button type="button" onClick={guardar} disabled={cargando || !detalles.length}>
                        {cargando ? 'Registrando...' : 'Confirmar recepción'}
                    </button>
                </>
            )}

            {mensaje && <p role="status">{mensaje}</p>}
        </section>
    );
};

export default RecepcionCard;
