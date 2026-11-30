import { useState } from 'react';
import CrearOrden from './realizarCard';
import OrdenesPendientes from './consultaCard';

const OrdenesCard = () => {
    const [recargar, setRecargar] = useState(0);

    return (
        <section>
            <CrearOrden onPedidoCreado={() => setRecargar(n => n + 1)} />
            <hr />
            <OrdenesPendientes recargar={recargar} />
        </section>
    );
};

export default OrdenesCard;