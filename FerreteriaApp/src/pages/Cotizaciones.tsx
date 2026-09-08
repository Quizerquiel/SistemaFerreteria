import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { ApiError } from '../api/client'
import { clientes as clientesApi, cotizaciones as cotizacionesApi, productos as productosApi } from '../api/resources'
import type { DetalleCotizacionItem, EstadoCotizacion, TipoPago } from '../api/types'
import { Badge, Button, EmptyState, ErrorBanner, Input, Modal, PageHeader, Select, Spinner, Td, Th } from '../components/ui'
import { formatDate, formatMoney } from '../lib/format'
import { useApi } from '../lib/useApi'

interface FilaDetalle extends DetalleCotizacionItem {
  key: number
}

const estadoTone: Record<EstadoCotizacion, 'green' | 'red' | 'amber' | 'slate'> = {
  Vigente: 'amber',
  Aprobada: 'green',
  Rechazada: 'red',
  Vencida: 'slate',
}

export default function Cotizaciones() {
  const navigate = useNavigate()
  const lista = useApi(() => cotizacionesApi.listar(), [])
  const clientesQuery = useApi(() => clientesApi.listar(), [])
  const productosQuery = useApi(() => productosApi.listar(), [])

  const [modalAbierto, setModalAbierto] = useState(false)
  const [clienteId, setClienteId] = useState<number | null>(null)
  const [fechaVencimiento, setFechaVencimiento] = useState('')
  const [filas, setFilas] = useState<FilaDetalle[]>([{ key: 1, productoId: 0, cantidad: 1, precioUnitario: 0 }])
  const [guardando, setGuardando] = useState(false)
  const [errorForm, setErrorForm] = useState<string | null>(null)

  const [convirtiendo, setConvirtiendo] = useState<number | null>(null)
  const [tipoPagoConversion, setTipoPagoConversion] = useState<TipoPago>('Contado')
  const [errorConversion, setErrorConversion] = useState<string | null>(null)

  function abrirNueva() {
    setClienteId(null)
    setFechaVencimiento('')
    setFilas([{ key: Date.now(), productoId: 0, cantidad: 1, precioUnitario: 0 }])
    setErrorForm(null)
    setModalAbierto(true)
  }

  function actualizarFila(key: number, cambios: Partial<FilaDetalle>) {
    setFilas((actual) => actual.map((f) => (f.key === key ? { ...f, ...cambios } : f)))
  }

  function seleccionarProducto(key: number, productoId: number) {
    const p = productosQuery.data?.find((x) => x.productoId === productoId)
    actualizarFila(key, { productoId, precioUnitario: p?.precioVenta ?? 0 })
  }

  function agregarFila() {
    setFilas((actual) => [...actual, { key: Date.now(), productoId: 0, cantidad: 1, precioUnitario: 0 }])
  }

  function quitarFila(key: number) {
    setFilas((actual) => actual.filter((f) => f.key !== key))
  }

  const total = filas.reduce((sum, f) => sum + f.cantidad * f.precioUnitario, 0)

  async function guardar() {
    setGuardando(true)
    setErrorForm(null)
    try {
      const detalle = filas.filter((f) => f.productoId > 0 && f.cantidad > 0)
      await cotizacionesApi.crear({
        clienteId,
        sucursalId: 1,
        nombreContacto: clienteId ? null : 'Cliente mostrador',
        fechaVencimiento: fechaVencimiento || null,
        detalle,
      })
      setModalAbierto(false)
      lista.reload()
    } catch (err) {
      setErrorForm(err instanceof ApiError ? err.message : 'No se pudo crear la cotizacion.')
    } finally {
      setGuardando(false)
    }
  }

  async function rechazar(id: number) {
    await cotizacionesApi.actualizarEstado(id, 'Rechazada')
    lista.reload()
  }

  async function confirmarConversion() {
    if (convirtiendo === null) return
    setErrorConversion(null)
    try {
      const venta = await cotizacionesApi.convertirEnVenta(convirtiendo, tipoPagoConversion, null)
      setConvirtiendo(null)
      lista.reload()
      navigate(`/ventas`, { state: { ventaId: venta.ventaId } })
    } catch (err) {
      setErrorConversion(err instanceof ApiError ? err.message : 'No se pudo convertir la cotizacion en venta.')
    }
  }

  return (
    <div>
      <PageHeader title="Cotizaciones" action={<Button onClick={abrirNueva}>+ Nueva cotizacion</Button>} />
      {lista.error && <ErrorBanner message={lista.error} />}

      {lista.loading ? (
        <Spinner />
      ) : !lista.data || lista.data.length === 0 ? (
        <EmptyState message="Aun no hay cotizaciones registradas." />
      ) : (
        <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white">
          <table className="w-full">
            <thead className="border-b border-slate-200 bg-slate-50">
              <tr>
                <Th>Cliente</Th>
                <Th>Fecha</Th>
                <Th>Vence</Th>
                <Th className="text-right">Total</Th>
                <Th>Estado</Th>
                <Th></Th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {lista.data.map((c) => (
                <tr key={c.cotizacionId} className="hover:bg-slate-50">
                  <Td className="font-medium text-slate-900">{c.cliente}</Td>
                  <Td>{formatDate(c.fechaCotizacion)}</Td>
                  <Td>{c.fechaVencimiento ? formatDate(c.fechaVencimiento) : '—'}</Td>
                  <Td className="text-right font-medium">{formatMoney(c.total)}</Td>
                  <Td>
                    <Badge tone={estadoTone[c.estado]}>{c.estado}</Badge>
                  </Td>
                  <Td>
                    {c.estado === 'Vigente' && (
                      <div className="flex justify-end gap-2">
                        <Button variant="ghost" onClick={() => rechazar(c.cotizacionId)}>
                          Rechazar
                        </Button>
                        <Button
                          variant="primary"
                          onClick={() => {
                            setConvirtiendo(c.cotizacionId)
                            setTipoPagoConversion('Contado')
                            setErrorConversion(null)
                          }}
                        >
                          Convertir en venta
                        </Button>
                      </div>
                    )}
                  </Td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {modalAbierto && (
        <Modal title="Nueva cotizacion" onClose={() => setModalAbierto(false)} wide>
          {errorForm && <ErrorBanner message={errorForm} />}
          <div className="grid grid-cols-2 gap-4">
            <Select label="Cliente (opcional)" value={clienteId ?? ''} onChange={(e) => setClienteId(e.target.value ? Number(e.target.value) : null)}>
              <option value="">Cliente mostrador</option>
              {clientesQuery.data?.map((c) => (
                <option key={c.clienteId} value={c.clienteId}>
                  {c.nombre}
                </option>
              ))}
            </Select>
            <Input label="Vence el (opcional)" type="date" value={fechaVencimiento} onChange={(e) => setFechaVencimiento(e.target.value)} />
          </div>

          <div className="mt-4">
            <p className="mb-2 text-sm font-medium text-slate-700">Productos</p>
            <div className="space-y-2">
              {filas.map((f) => (
                <div key={f.key} className="flex items-center gap-2">
                  <select
                    className="flex-1 rounded-lg border border-slate-300 px-3 py-2 text-sm"
                    value={f.productoId}
                    onChange={(e) => seleccionarProducto(f.key, Number(e.target.value))}
                  >
                    <option value={0}>Selecciona producto...</option>
                    {productosQuery.data?.map((p) => (
                      <option key={p.productoId} value={p.productoId}>
                        {p.sku} — {p.nombre}
                      </option>
                    ))}
                  </select>
                  <input
                    type="number"
                    min={1}
                    placeholder="Cant."
                    value={f.cantidad}
                    onChange={(e) => actualizarFila(f.key, { cantidad: Number(e.target.value) })}
                    className="w-20 rounded-lg border border-slate-300 px-2 py-2 text-sm"
                  />
                  <input
                    type="number"
                    min={0}
                    step="0.01"
                    placeholder="Precio"
                    value={f.precioUnitario}
                    onChange={(e) => actualizarFila(f.key, { precioUnitario: Number(e.target.value) })}
                    className="w-24 rounded-lg border border-slate-300 px-2 py-2 text-sm"
                  />
                  <button onClick={() => quitarFila(f.key)} className="text-xs text-red-500 hover:underline">
                    Quitar
                  </button>
                </div>
              ))}
            </div>
            <button onClick={agregarFila} className="mt-2 text-sm font-medium text-orange-600 hover:underline">
              + Agregar producto
            </button>
          </div>

          <div className="mt-4 flex items-center justify-between border-t border-slate-200 pt-4">
            <span className="text-sm font-medium text-slate-600">Total</span>
            <span className="text-xl font-bold text-slate-900">{formatMoney(total)}</span>
          </div>

          <div className="mt-5 flex justify-end gap-2">
            <Button variant="secondary" onClick={() => setModalAbierto(false)}>
              Cancelar
            </Button>
            <Button onClick={guardar} disabled={guardando || filas.every((f) => f.productoId === 0)}>
              {guardando ? 'Guardando...' : 'Guardar cotizacion'}
            </Button>
          </div>
        </Modal>
      )}

      {convirtiendo !== null && (
        <Modal title="Convertir en venta" onClose={() => setConvirtiendo(null)}>
          {errorConversion && <ErrorBanner message={errorConversion} />}
          <Select label="Tipo de pago" value={tipoPagoConversion} onChange={(e) => setTipoPagoConversion(e.target.value as TipoPago)}>
            <option value="Contado">Contado</option>
            <option value="Credito">Credito</option>
          </Select>
          <div className="mt-5 flex justify-end gap-2">
            <Button variant="secondary" onClick={() => setConvirtiendo(null)}>
              Cancelar
            </Button>
            <Button onClick={confirmarConversion}>Confirmar</Button>
          </div>
        </Modal>
      )}
    </div>
  )
}
