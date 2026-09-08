import { Link } from 'react-router-dom'
import { productos, reportes } from '../api/resources'
import { Card, ErrorBanner, Spinner } from '../components/ui'
import { formatMoney, todayIso } from '../lib/format'
import { useApi } from '../lib/useApi'

function Kpi({ label, value, tone = 'slate' }: { label: string; value: string; tone?: 'slate' | 'red' | 'green' | 'amber' }) {
  const toneClass = { slate: 'text-slate-900', red: 'text-red-600', green: 'text-emerald-600', amber: 'text-amber-600' }[tone]
  return (
    <Card className="p-5">
      <p className="text-sm text-slate-500">{label}</p>
      <p className={`mt-2 text-3xl font-bold ${toneClass}`}>{value}</p>
    </Card>
  )
}

export default function Dashboard() {
  const hoy = todayIso()
  const ventasHoy = useApi(() => reportes.ventas(hoy, hoy), [hoy])
  const listaProductos = useApi(() => productos.listar(), [])
  const alertas = useApi(() => reportes.stockBajo(), [])
  const cuentasPorCobrar = useApi(() => reportes.cuentasPorCobrar(), [])

  const loading = ventasHoy.loading || listaProductos.loading || alertas.loading || cuentasPorCobrar.loading
  const error = ventasHoy.error ?? listaProductos.error ?? alertas.error ?? cuentasPorCobrar.error

  const totalPorCobrar = cuentasPorCobrar.data?.reduce((sum, c) => sum + c.saldoPendiente, 0) ?? 0

  return (
    <div>
      <h1 className="mb-6 text-2xl font-semibold text-slate-900">Dashboard</h1>
      {error && <ErrorBanner message={error} />}
      {loading ? (
        <Spinner />
      ) : (
        <>
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
            <Kpi label="Ventas de hoy" value={formatMoney(ventasHoy.data?.totalVentas ?? 0)} tone="green" />
            <Kpi label="Productos activos" value={String(listaProductos.data?.filter((p) => p.activo).length ?? 0)} />
            <Kpi
              label="Alertas de stock bajo"
              value={String(alertas.data?.length ?? 0)}
              tone={(alertas.data?.length ?? 0) > 0 ? 'amber' : 'slate'}
            />
            <Kpi label="Cuentas por cobrar" value={formatMoney(totalPorCobrar)} tone={totalPorCobrar > 0 ? 'red' : 'slate'} />
          </div>

          <div className="mt-6 grid grid-cols-1 gap-4 lg:grid-cols-2">
            <Card className="p-5">
              <h2 className="mb-3 font-semibold text-slate-900">Productos con stock bajo</h2>
              {alertas.data && alertas.data.length > 0 ? (
                <ul className="divide-y divide-slate-100">
                  {alertas.data.slice(0, 6).map((p) => (
                    <li key={p.productoId} className="flex items-center justify-between py-2 text-sm">
                      <span className="text-slate-700">{p.nombre}</span>
                      <span className="font-medium text-amber-600">
                        {p.stockActual} / {p.stockMinimo}
                      </span>
                    </li>
                  ))}
                </ul>
              ) : (
                <p className="text-sm text-slate-400">Ningun producto por debajo del stock minimo.</p>
              )}
              <Link to="/inventario" className="mt-3 inline-block text-sm font-medium text-orange-600 hover:underline">
                Ver inventario completo →
              </Link>
            </Card>

            <Card className="p-5">
              <h2 className="mb-3 font-semibold text-slate-900">Clientes con saldo pendiente</h2>
              {cuentasPorCobrar.data && cuentasPorCobrar.data.length > 0 ? (
                <ul className="divide-y divide-slate-100">
                  {cuentasPorCobrar.data.slice(0, 6).map((c) => (
                    <li key={c.clienteId} className="flex items-center justify-between py-2 text-sm">
                      <span className="text-slate-700">{c.cliente}</span>
                      <span className="font-medium text-red-600">{formatMoney(c.saldoPendiente)}</span>
                    </li>
                  ))}
                </ul>
              ) : (
                <p className="text-sm text-slate-400">Ningun cliente tiene saldo pendiente.</p>
              )}
              <Link to="/clientes" className="mt-3 inline-block text-sm font-medium text-orange-600 hover:underline">
                Ver clientes →
              </Link>
            </Card>
          </div>
        </>
      )}
    </div>
  )
}
