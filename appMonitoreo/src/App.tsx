
import { Routes, Route, Navigate, useNavigate } from 'react-router';

import MainLayout from './layouts/mainLayout';
import ComponentesCard from './views/InventoryView/componentesCard';
import OrdenesView from './views/OrdenesView/ordenesView';
import RecepcionCard from './views/InventoryView/recepcionCard';
import ExistenciasCard from './views/InventoryView/existenciasCard';

const RecepcionesPage = () => {
    const navigate = useNavigate();

    return (
        <RecepcionCard
            onRecepcionConfirmada={() => navigate('/inventario')}
        />
    );
};

function App() {
    return (
        <Routes>
            <Route element={<MainLayout />}>
                <Route index element={<Navigate to="/componentes" replace />} />
                <Route path="componentes" element={<ComponentesCard />} />
                <Route path="ordenes" element={<OrdenesView />} />
                <Route path="recepciones" element={<RecepcionesPage />} />
                <Route path="inventario" element={<ExistenciasCard recargar={0} />} />
                <Route path="*" element={<h2>Página no encontrada</h2>} />
            </Route>
        </Routes>
    );
}

export default App;
