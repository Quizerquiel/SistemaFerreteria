import { useState } from 'react'
import { reportes } from '../api/resources'
import { Card, EmptyState, ErrorBanner, Input, PageHeader, Spinner, Td, Th } from '../components/ui'
import { daysAgoIso, formatMoney, todayIso } from '../lib/format'
import { useApi } from '../lib/useApi'

export default function Reportes() {
  const [desde, setDesde] = useState(daysAgoIso(30))
  const [hasta, setHasta] = useState(todayIso())

  const ventas = useApi(() => reportes.ventas(desde, hasta), [desde, hasta])
  const masVendidos = useApi(() => reportes.productosMasVendidos(desde, hasta, 8), [desde, hasta])
  const comprasProveedor = useApi(() => reportes.comprasPorProveedor(desde, hasta), [desde, hasta])
  const utilidad = useApi(() => reportes.utilidad(desde, hasta), [desde, hasta])
  const stockBajo = useApi(() => reportes.stockBajo(), [])
  const cuentasPorCobrar = useApi(() => reportes.cuentasPorCobrar(), [])

  const error = ventas.error ?? masVendidos.error ?? comprasProveedor.error ?? utilidad.error

  return (
    <div>
      <PageHeader title="Reportes" />
      {error && <ErrorBanner message={error} />}

      <div className="mb-6 flex gap-4">
        <Input label="Desde" type="date" value={desde} onChange={(e) => setDesde(e.target.value)} />
        <Input label="Hasta" type="date" value={hasta} onChange={(e) => setHasta(e.target.value)} />
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
        <Card className="p-5">
          <p className="text-sm text-slate-500">Total vendido</p>
          <p className="mt-1 text-2xl font-bold text-slate-900">{ventas.loading ? '…' : formatMoney(ventas.data?.totalVentas ?? 0)}</p>
          <p className="mt-1 text-xs text-slate-400">{ventas.data?.cantidadVentas ?? 0} ventas · ticket prom. {formatMoney(ventas.data?.ticketPromedio ?? 0)}</p>
        </Card>
        <Card className="p-5">
          <p className="text-sm text-slate-500">Costo estimado</p>
          <p className="mt-1 text-2xl font-bold text-slate-900">{utilidad.loading ? '…' : formatMoney(utilidad.data?.costoEstimado ?? 0)}</p>
        </Card>
        <Card className="p-5">
          <p className="text-sm text-slate-500">Utilidad estimada</p>
          <p className="mt-1 text-2xl font-bold text-emerald-600">{utilidad.loading ? '…' : formatMoney(utilidad.data?.utilidadEstimada ?? 0)}</p>
        </Card>
      </div>

      <div className="mt-6 grid grid-cols-1 gap-6 lg:grid-cols-2">
        <Card className="p-5">
          <h2 className="mb-3 font-semibold text-slate-900">Productos mas vendidos</h2>
          {masVendidos.loading ? (
            <Spinner />
          ) : !masVendidos.data || masVendidos.data.length === 0 ? (
            <EmptyState message="No hay ventas en el rango seleccionado." />
          ) : (
            <table className="w-full">
              <thead>
                <tr className="border-b border-slate-200 text-left text-xs font-semibold uppercase text-slate-500">
                  <th className="py-2">Producto</th>
                  <th className="py-2 text-right">Cantidad</th>
                  <th className="py-2 text-right">Total</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100">
                {masVendidos.data.map((p) => (
                  <tr key={p.productoId}>
                    <td className="py-2 text-sm font-medium text-slate-900">{p.nombre}</td>
                    <td className="py-2 text-right text-sm">{p.cantidadVendida}</td>
                    <td className="py-2 text-right text-sm font-medium">{formatMoney(p.totalVendido)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </Card>

        <Card className="p-5">
          <h2 className="mb-3 font-semibold text-slate-900">Compras por proveedor</h2>
          {comprasProveedor.loading ? (
            <Spinner />
          ) : !comprasProveedor.data || comprasProveedor.data.length === 0 ? (
            <EmptyState message="No hay compras en el rango seleccionado." />
          ) : (
            <table className="w-full">
              <thead>
                <tr className="border-b border-slate-200 text-left text-xs font-semibold uppercase text-slate-500">
                  <th className="py-2">Proveedor</th>
                  <th className="py-2 text-right">Compras</th>
                  <th className="py-2 text-right">Total</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100">
                {comprasProveedor.data.map((p) => (
                  <tr key={p.proveedorId}>
                    <td className="py-2 text-sm font-medium text-slate-900">{p.proveedor}</td>
                    <td className="py-2 text-right text-sm">{p.cantidadCompras}</td>
                    <td className="py-2 text-right text-sm font-medium">{formatMoney(p.totalComprado)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </Card>

        <Card className="p-5">
          <h2 className="mb-3 font-semibold text-slate-900">Stock bajo minimo (actual)</h2>
          {stockBajo.loading ? (
            <Spinner />
          ) : !stockBajo.data || stockBajo.data.length === 0 ? (
            <EmptyState message="Ningun producto esta por debajo de su stock minimo." />
          ) : (
            <table className="w-full">
              <thead>
                <tr className="border-b border-slate-200 text-left text-xs font-semibold uppercase text-slate-500">
                  <Th className="py-2">Producto</Th>
                  <Th className="py-2 text-right">Actual</Th>
                  <Th className="py-2 text-right">Minimo</Th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100">
                {stockBajo.data.map((p) => (
                  <tr key={p.productoId}>
                    <Td className="font-medium text-slate-900">{p.nombre}</Td>
                    <Td className="text-right font-semibold text-amber-600">{p.stockActual}</Td>
                    <Td className="text-right text-slate-500">{p.stockMinimo}</Td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </Card>

        <Card className="p-5">
          <h2 className="mb-3 font-semibold text-slate-900">Cuentas por cobrar (actual)</h2>
          {cuentasPorCobrar.loading ? (
            <Spinner />
          ) : !cuentasPorCobrar.data || cuentasPorCobrar.data.length === 0 ? (
            <EmptyState message="Ningun cliente tiene saldo pendiente." />
          ) : (
            <table className="w-full">
              <thead>
                <tr className="border-b border-slate-200 text-left text-xs font-semibold uppercase text-slate-500">
                  <Th className="py-2">Cliente</Th>
                  <Th className="py-2 text-right">Saldo</Th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100">
                {cuentasPorCobrar.data.map((c) => (
                  <tr key={c.clienteId}>
                    <Td className="font-medium text-slate-900">{c.cliente}</Td>
                    <Td className="text-right font-semibold text-red-600">{formatMoney(c.saldoPendiente)}</Td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </Card>
      </div>
    </div>
  )
}
