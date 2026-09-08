import { NavLink, Outlet } from 'react-router-dom'

const links = [
  { to: '/', label: 'Dashboard', icon: '📊', end: true },
  { to: '/pos', label: 'Punto de venta', icon: '🧾' },
  { to: '/productos', label: 'Productos', icon: '🔧' },
  { to: '/inventario', label: 'Inventario', icon: '📦' },
  { to: '/compras', label: 'Compras', icon: '🚚' },
  { to: '/proveedores', label: 'Proveedores', icon: '🏭' },
  { to: '/clientes', label: 'Clientes', icon: '👥' },
  { to: '/cotizaciones', label: 'Cotizaciones', icon: '📝' },
  { to: '/ventas', label: 'Ventas', icon: '💵' },
  { to: '/caja', label: 'Caja', icon: '💰' },
  { to: '/reportes', label: 'Reportes', icon: '📈' },
]

export default function Layout() {
  return (
    <div className="flex h-screen bg-slate-50">
      <aside className="flex w-60 shrink-0 flex-col border-r border-slate-200 bg-white">
        <div className="border-b border-slate-200 px-5 py-4">
          <h1 className="text-lg font-bold text-slate-900">El Martillo</h1>
          <p className="text-xs text-slate-500">Sistema de Ferreteria</p>
        </div>
        <nav className="flex-1 space-y-0.5 overflow-y-auto p-3">
          {links.map((link) => (
            <NavLink
              key={link.to}
              to={link.to}
              end={link.end}
              className={({ isActive }) =>
                `flex items-center gap-2.5 rounded-lg px-3 py-2 text-sm font-medium transition-colors ${
                  isActive ? 'bg-orange-50 text-orange-700' : 'text-slate-600 hover:bg-slate-100'
                }`
              }
            >
              <span>{link.icon}</span>
              {link.label}
            </NavLink>
          ))}
        </nav>
        <div className="border-t border-slate-200 px-5 py-3 text-xs text-slate-400">Administrador Demo</div>
      </aside>
      <main className="flex-1 overflow-y-auto p-8">
        <Outlet />
      </main>
    </div>
  )
}
