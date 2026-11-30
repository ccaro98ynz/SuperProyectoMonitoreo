
import { useEffect, useState } from 'react';
import { fetchExistencias } from '../../services/inventario';
import type { Existencia } from '../../types/inventarioDtos';

interface Props {
    recargar: number;
}

const ExistenciasCard = ({ recargar }: Props) => {
    const [existencias, setExistencias] = useState<Existencia[]>([]);
    const [error, setError] = useState('');

    useEffect(() => {
        fetchExistencias()
            .then(data => {
                setExistencias(data);
                setError('');
            })
            .catch(e => setError(String(e)));
    }, [recargar]);

    return (
        <section>
            <h2>Existencias reales</h2>

            {error && <p>{error}</p>}

            <table border={1}>
                <thead>
                    <tr>
                        <th>Código</th>
                        <th>Componente</th>
                        <th>Cantidad disponible</th>
                        <th>Última actualización</th>
                    </tr>
                </thead>

                <tbody>
                    {existencias.map(i => (
                        <tr key={i.idComponente}>
                            <td>{i.codigo}</td>
                            <td>{i.componente}</td>
                            <td>{i.cantidadDisponible}</td>
                            <td>{new Date(i.fechaActualizacion).toLocaleString()}</td>
                        </tr>
                    ))}
                </tbody>
            </table>

            {!existencias.length && !error && <p>No hay existencias registradas.</p>}
        </section>
    );
};

export default ExistenciasCard;
