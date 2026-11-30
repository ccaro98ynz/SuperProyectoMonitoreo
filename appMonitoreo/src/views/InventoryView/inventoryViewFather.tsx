import { useState } from 'react';
import ComponentesCard from './componentesCard';
import OrdenesView from '../OrdenesView/ordenesView';
import RecepcionCard from './recepcionCard';
import ExistenciasCard from './existenciasCard';

const InventoryViewFather = () => {
    const [recargar, setRecargar] = useState(0);

    return (
        <main>
            <h1>Administración de inventario</h1>

            <ComponentesCard />
            <hr />

            <OrdenesView />
            <hr />

            <RecepcionCard onRecepcionConfirmada={() => setRecargar(n => n + 1)} />
            <hr />

            <ExistenciasCard recargar={recargar} />
        </main>
    );
};

export default InventoryViewFather;