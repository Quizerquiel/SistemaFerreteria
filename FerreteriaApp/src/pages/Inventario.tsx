import { useState } from 'react'
import { ApiError } from '../api/client'
import { inventario } from '../api/resources'
import type { Existencia, MovimientoInventario } from '../api/types'
import { Badge, Button, EmptyState, ErrorBanner, Input, Modal, PageHeader, Spinner, Td, Th } from '../components/ui'
import { formatDateTime } from '../lib/format'
import { useApi } from '../lib/useApi'

const SUCURSAL_ID = 1

const tipoTone: Record<string, 'green' | 'red' | 'amber' | 'slate' | 'blue'> = {
  Compra: 'green',
  Venta: 'blue',
  Ajuste: 'slate',
  Merma: 'red',
  Devolucion: 'amber',
  Traslado: 'slate',
}

export default function Inventario() {
  const existencias = useApi(() => inventario.existencias(SUCURSAL_ID), [])

  const [ajusteAbierto, setAjusteAbierto] = useState<Existencia | null>(null)
  const [modo, setModo] = useState<'ajuste' | 'merma'>('ajuste')
  const [cantidad, setCantidad] = useState(0)
  const [motivo, setMotivo] = useState('')
  const [guardando, setGuardando] = useState(false)
  const [errorForm, setErrorForm] = useState<string | null>(null)

  const [kardexAbierto, setKardexAbierto] = useState<Existencia | null>(null)
  const [movimientos, setMovimientos] = useState<MovimientoInventario[]>([])
  const [cargandoKardex, setCargandoKardex] = useState(false)

  function abrirAjuste(e: Existencia, m: 'ajuste' | 'merma') {
    setAjusteAbierto(e)
    setModo(m)
    setCantidad(0)
    setMotivo('')
    setErrorForm(null)
  }

  async function guardarAjuste() {
    if (!ajusteAbierto) return
    setGuardando(true)
    setErrorForm(null)
    try {
      if (modo === 'ajuste') {
        await inventario.ajustar({ productoId: ajusteAbierto.productoId, sucursalId: SUCURSAL_ID, cantidad, motivo })
      } else {
        await inventario.registrarMerma({ productoId: ajusteAbierto.productoId, sucursalId: SUCURSAL_ID, cantidad: Math.abs(cantidad), motivo })
      }
      setAjusteAbierto(null)
      existencias.reload()
    } catch (err) {
      setErrorForm(err instanceof ApiError ? err.message : 'No se pudo registrar el movimiento.')
    } finally {
      setGuardando(false)
    }
  }

  async function verKardex(e: Existencia) {
    setKardexAbierto(e)
    setCargandoKardex(true)
    try {
      setMovimientos(await inventario.kardex(e.productoId))
    } finally {
      setCargandoKardex(false)
    }
  }

  return (
    <div>
      <PageHeader title="Inventario" subtitle="Existencias por producto en la sucursal central" />
      {existencias.error && <ErrorBanner message={existencias.error} />}

      {existencias.loading ? (
        <Spinner />
      ) : !existencias.data || existencias.data.length === 0 ? (
        <EmptyState message="No hay existencias registradas." />
      ) : (
        <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white">
          <table className="w-full">
            <thead className="border-b border-slate-200 bg-slate-50">
              <tr>
                <Th>SKU</Th>
                <Th>Producto</Th>
                <Th className="text-right">Existencia</Th>
                <Th className="text-right">Minimo</Th>
                <Th>Estado</Th>
                <Th></Th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {existencias.data.map((e) => {
                const bajo = e.cantidadActual < e.stockMinimo
                return (
                  <tr key={e.productoId} className="hover:bg-slate-50">
                    <Td className="font-mono text-xs">{e.sku}</Td>
                    <Td className="font-medium text-slate-900">{e.nombre}</Td>
                    <Td className={`text-right font-semibold ${bajo ? 'text-amber-600' : 'text-slate-700'}`}>{e.cantidadActual}</Td>
                    <Td className="text-right text-slate-500">{e.stockMinimo}</Td>
                    <Td>{bajo ? <Badge tone="amber">Stock bajo</Badge> : <Badge tone="green">OK</Badge>}</Td>
                    <Td>
                      <div className="flex justify-end gap-2">
                        <Button variant="ghost" onClick={() => verKardex(e)}>
                          Kardex
                        </Button>
                        <Button variant="ghost" onClick={() => abrirAjuste(e, 'ajuste')}>
                          Ajustar
                        </Button>
                        <Button variant="ghost" onClick={() => abrirAjuste(e, 'merma')}>
                          Merma
                        </Button>
                      </div>
                    </Td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        </div>
      )}

      {ajusteAbierto && (
        <Modal title={modo === 'ajuste' ? `Ajustar: ${ajusteAbierto.nombre}` : `Registrar merma: ${ajusteAbierto.nombre}`} onClose={() => setAjusteAbierto(null)}>
          {errorForm && <ErrorBanner message={errorForm} />}
          <p className="mb-3 text-sm text-slate-500">Existencia actual: {ajusteAbierto.cantidadActual}</p>
          <Input
            label={modo === 'ajuste' ? 'Cantidad a sumar/restar (usa negativo para restar)' : 'Cantidad a dar de baja'}
            type="number"
            value={cantidad}
            onChange={(e) => setCantidad(Number(e.target.value))}
            className="mb-3"
          />
          <Input label="Motivo" value={motivo} onChange={(e) => setMotivo(e.target.value)} />
          <div className="mt-5 flex justify-end gap-2">
            <Button variant="secondary" onClick={() => setAjusteAbierto(null)}>
              Cancelar
            </Button>
            <Button onClick={guardarAjuste} disabled={guardando || cantidad === 0 || !motivo}>
              {guardando ? 'Guardando...' : 'Confirmar'}
            </Button>
          </div>
        </Modal>
      )}

      {kardexAbierto && (
        <Modal title={`Kardex: ${kardexAbierto.nombre}`} onClose={() => setKardexAbierto(null)} wide>
          {cargandoKardex ? (
            <Spinner />
          ) : movimientos.length === 0 ? (
            <EmptyState message="Este producto no tiene movimientos registrados." />
          ) : (
            <div className="max-h-96 overflow-y-auto">
              <table className="w-full">
                <thead className="sticky top-0 bg-white">
                  <tr className="border-b border-slate-200 text-left text-xs font-semibold uppercase text-slate-500">
                    <th className="py-2">Fecha</th>
                    <th className="py-2">Tipo</th>
                    <th className="py-2 text-right">Cantidad</th>
                    <th className="py-2">Motivo</th>
                    <th className="py-2">Usuario</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100">
                  {movimientos.map((m) => (
                    <tr key={m.movimientoId}>
                      <td className="py-2 text-sm text-slate-500">{formatDateTime(m.fechaMovimiento)}</td>
                      <td className="py-2">
                        <Badge tone={tipoTone[m.tipoMovimiento] ?? 'slate'}>{m.tipoMovimiento}</Badge>
                      </td>
                      <td className={`py-2 text-right text-sm font-medium ${m.cantidad < 0 ? 'text-red-600' : 'text-emerald-600'}`}>
                        {m.cantidad > 0 ? '+' : ''}
                        {m.cantidad}
                      </td>
                      <td className="py-2 text-sm text-slate-500">{m.motivo ?? '—'}</td>
                      <td className="py-2 text-sm text-slate-500">{m.usuario}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </Modal>
      )}
    </div>
  )
}
