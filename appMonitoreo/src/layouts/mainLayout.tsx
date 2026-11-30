
import { NavLink, Outlet } from 'react-router';

const MainLayout = () => {
    const enlaces = [
        { ruta: '/componentes', nombre: 'Componentes' },
        { ruta: '/ordenes', nombre: 'Órdenes' },
        { ruta: '/recepciones', nombre: 'Recepciones' },
        { ruta: '/inventario', nombre: 'Existencias' }
    ];

    return (
        <div className="min-vh-100 bg-body-tertiary">
            <nav className="navbar navbar-dark bg-dark">
                <div className="container-fluid">
                    <NavLink className="navbar-brand" to="/componentes">
                        Monitoreo REST
                    </NavLink>

                    <div className="d-flex flex-wrap gap-2">
                        {enlaces.map(e => (
                            <NavLink
                                key={e.ruta}
                                to={e.ruta}
                                className={({ isActive }) =>
                                    `btn btn-sm ${isActive ? 'btn-light' : 'btn-outline-light'}`
                                }
                            >
                                {e.nombre}
                            </NavLink>
                        ))}
                    </div>
                </div>
            </nav>

            <main className="container-fluid px-3 px-md-4 py-4">
                <Outlet />
            </main>
        </div>
    );
};

export default MainLayout;
