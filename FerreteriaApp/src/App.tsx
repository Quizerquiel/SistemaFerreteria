import { HashRouter, Route, Routes } from 'react-router-dom'
import Layout from './components/Layout'
import Caja from './pages/Caja'
import Clientes from './pages/Clientes'
import Compras from './pages/Compras'
import Cotizaciones from './pages/Cotizaciones'
import Dashboard from './pages/Dashboard'
import Inventario from './pages/Inventario'
import Productos from './pages/Productos'
import Proveedores from './pages/Proveedores'
import PuntoDeVenta from './pages/PuntoDeVenta'
import Reportes from './pages/Reportes'
import Ventas from './pages/Ventas'

// HashRouter: al empaquetar con Tauri la app se sirve desde archivo local (file://),
// donde el enrutamiento por historial (BrowserRouter) no funciona.
function App() {
  return (
    <HashRouter>
      <Routes>
        <Route element={<Layout />}>
          <Route index element={<Dashboard />} />
          <Route path="pos" element={<PuntoDeVenta />} />
          <Route path="productos" element={<Productos />} />
          <Route path="inventario" element={<Inventario />} />
          <Route path="compras" element={<Compras />} />
          <Route path="proveedores" element={<Proveedores />} />
          <Route path="clientes" element={<Clientes />} />
          <Route path="cotizaciones" element={<Cotizaciones />} />
          <Route path="ventas" element={<Ventas />} />
          <Route path="caja" element={<Caja />} />
          <Route path="reportes" element={<Reportes />} />
        </Route>
      </Routes>
    </HashRouter>
  )
}

export default App
