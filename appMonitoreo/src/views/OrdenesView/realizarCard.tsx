import { useEffect, useState } from 'react';
import {
    fetchProveedores,
    fetchComponentesProveedor,
    realizarPedido
} from '../../services/ordenes';

import type {
    Proveedor,
    ComponentesVenta,
    ContenidoPedido
} from '../../types/ordenesDtos';

interface Props {
    onPedidoCreado: () => void;
}

const CrearOrden = ({ onPedidoCreado }: Props) => {

    const [proveedores, setProveedores] = useState<Proveedor[]>([]);
    const [componentes, setComponentes] = useState<ComponentesVenta[]>([]);
    const [proveedorId, setProveedorId] = useState(0);
    const [componenteId, setComponenteId] = useState(0);
    const [cantidad, setCantidad] = useState(1);
    const [contenido, setContenido] = useState<ContenidoPedido[]>([]);
    const [mensaje, setMensaje] = useState('');
    const [cargando, setCargando] = useState(false);

    // Obtener automáticamente el precio del componente.
    const componenteSeleccionado = componentes.find(
        c => c.ventaId === componenteId
    );

    const precio = componenteSeleccionado?.precio ?? 0;

    useEffect(() => {
        fetchProveedores()
            .then(setProveedores)
            .catch(error => setMensaje(String(error)));
    }, []);

    const seleccionarProveedor = async (id: number) => {
        setProveedorId(id);
        setComponenteId(0);
        setCantidad(1);
        setComponentes([]);
        setContenido([]);
        setMensaje('');

        if (!id) return;

        try {
            const datos = await fetchComponentesProveedor(id);
            setComponentes(datos);
        } catch (error) {
            setMensaje(String(error));
        }
    };

    const agregar = () => {

        if (
            !componenteSeleccionado ||
            !Number.isInteger(cantidad) ||
            cantidad <= 0 ||
            !Number.isFinite(precio) ||
            precio <= 0
        ) {
            return setMensaje('Datos inválidos.');
        }

        if (contenido.some(c => c.componenteId === componenteId)) {
            return setMensaje('El componente ya está agregado.');
        }

        setContenido(prev => [
            ...prev,
            {
                componenteId,
                cantidadOrdenada: cantidad,
                precioUnitario: precio
            }
        ]);

        setComponenteId(0);
        setCantidad(1);
        setMensaje('');
    };

    const guardar = async () => {

        if (!proveedorId || !contenido.length) {
            return setMensaje(
                'Selecciona un proveedor y agrega componentes.'
            );
        }

        if (cargando) return;

        setCargando(true);
        setMensaje('');

        try {
            const resultado = await realizarPedido({
                idProveedor: proveedorId,
                contenido
            });

            setMensaje(`Pedido registrado: ${resultado.folioOrden}`);

            setContenido([]);
            setComponenteId(0);
            setCantidad(1);

            onPedidoCreado();

        } catch (error) {
            setMensaje(String(error));
        } finally {
            setCargando(false);
        }
    };

    const quitar = (id: number) => {
        setContenido(prev =>
            prev.filter(c => c.componenteId !== id)
        );
    };

    const total = contenido.reduce(
        (suma, item) =>
            suma + item.cantidadOrdenada * item.precioUnitario,
        0
    );

    return (
        <section className="container-fluid py-3">

            <h2 className="mb-4">Realizar orden de compra</h2>

            <div className="card shadow-sm mb-4">
                <div className="card-body">

                    <div className="mb-3">
                        <label className="form-label">
                            Proveedor
                        </label>

                        <select
                            className="form-select"
                            value={proveedorId}
                            disabled={cargando}
                            onChange={e =>
                                seleccionarProveedor(Number(e.target.value))
                            }
                        >
                            <option value={0}>
                                Seleccionar proveedor
                            </option>

                            {proveedores.map(p => (
                                <option
                                    key={p.idProveedor}
                                    value={p.idProveedor}
                                >
                                    {p.nombre}
                                </option>
                            ))}
                        </select>
                    </div>

                    <h5 className="mb-3">Agregar componente</h5>

                    <div className="row g-3">

                        <div className="col-md-6">
                            <label className="form-label">
                                Componente
                            </label>

                            <select
                                className="form-select"
                                value={componenteId}
                                onChange={e =>
                                    setComponenteId(Number(e.target.value))
                                }
                                disabled={!proveedorId || cargando}
                            >
                                <option value={0}>
                                    Seleccionar componente
                                </option>

                                {componentes.map(c => (
                                    <option
                                        key={c.ventaId}
                                        value={c.ventaId}
                                    >
                                        {c.nombre}
                                    </option>
                                ))}
                            </select>
                        </div>

                        <div className="col-md-3">
                            <label className="form-label">
                                Cantidad
                            </label>

                            <input
                                className="form-control"
                                type="number"
                                min={1}
                                step={1}
                                value={cantidad}
                                disabled={cargando}
                                onChange={e =>
                                    setCantidad(Number(e.target.value))
                                }
                            />
                        </div>

                        <div className="col-md-3">
                            <label className="form-label">
                                Precio unitario
                            </label>

                            <div className="input-group">
                                <span className="input-group-text">
                                    $
                                </span>

                                <input
                                    className="form-control bg-light"
                                    type="text"
                                    value={precio.toFixed(2)}
                                    readOnly
                                />
                            </div>
                        </div>

                    </div>

                    <div className="mt-3">
                        <p className="text-secondary">
                            Subtotal:

                            <strong className="ms-2 text-dark">
                                ${(cantidad * precio).toFixed(2)}
                            </strong>
                        </p>

                        <button
                            type="button"
                            className="btn btn-primary"
                            onClick={agregar}
                            disabled={
                                !componenteSeleccionado ||
                                cantidad <= 0 ||
                                cargando
                            }
                        >
                            Agregar componente
                        </button>
                    </div>

                </div>
            </div>

            <div className="card shadow-sm">
                <div className="card-body">

                    <h4 className="mb-3">Contenido del pedido</h4>

                    <div className="table-responsive">

                        <table className="table table-striped table-hover align-middle">

                            <thead className="table-dark">
                                <tr>
                                    <th>Componente</th>
                                    <th>Cantidad</th>
                                    <th>Precio unitario</th>
                                    <th>Subtotal</th>
                                    <th>Acciones</th>
                                </tr>
                            </thead>

                            <tbody>

                                {contenido.length === 0 && (
                                    <tr>
                                        <td
                                            colSpan={5}
                                            className="text-center text-muted py-4"
                                        >
                                            No hay componentes agregados.
                                        </td>
                                    </tr>
                                )}

                                {contenido.map(item => (
                                    <tr key={item.componenteId}>

                                        <td>
                                            {
                                                componentes.find(
                                                    c => c.ventaId === item.componenteId
                                                )?.nombre
                                            }
                                        </td>

                                        <td>
                                            {item.cantidadOrdenada}
                                        </td>

                                        <td>
                                            ${item.precioUnitario.toFixed(2)}
                                        </td>

                                        <td>
                                            ${
                                                (
                                                    item.cantidadOrdenada *
                                                    item.precioUnitario
                                                ).toFixed(2)
                                            }
                                        </td>

                                        <td>
                                            <button
                                                type="button"
                                                className="btn btn-outline-danger btn-sm"
                                                disabled={cargando}
                                                onClick={() =>
                                                    quitar(item.componenteId)
                                                }
                                            >
                                                Quitar
                                            </button>
                                        </td>

                                    </tr>
                                ))}

                            </tbody>

                        </table>

                    </div>

                    <div className="d-flex justify-content-end my-3">
                        <h4>Total: ${total.toFixed(2)}</h4>
                    </div>

                    <div className="d-flex justify-content-end">

                        <button
                            type="button"
                            className="btn btn-success"
                            onClick={guardar}
                            disabled={cargando || contenido.length === 0}
                        >
                            {cargando
                                ? 'Guardando...'
                                : 'Realizar pedido'}
                        </button>

                    </div>

                </div>
            </div>

            {mensaje && (
                <div className="alert alert-info mt-3" role="status">
                    {mensaje}
                </div>
            )}

        </section>
    );
};

export default CrearOrden;