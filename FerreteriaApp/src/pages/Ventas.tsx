import { useState } from 'react'
import { ApiError } from '../api/client'
import { ventas as ventasApi } from '../api/resources'
import type { VentaDetail } from '../api/types'
import { Badge, Button, EmptyState, ErrorBanner, Input, Modal, PageHeader, Select, Spinner, Td, Th } from '../components/ui'
import { formatDateTime, formatMoney } from '../lib/format'
import { useApi } from '../lib/useApi'

export default function Ventas() {
  const lista = useApi(() => ventasApi.listar(), [])

  const [detalle, setDetalle] = useState<VentaDetail | null>(null)
  const [cargandoDetalle, setCargandoDetalle] = useState(false)
  const [accionError, setAccionError] = useState<string | null>(null)

  const [pagoAbierto, setPagoAbierto] = useState(false)
  const [monto, setMonto] = useState(0)
  const [formaPago, setFormaPago] = useState<'Efectivo' | 'Tarjeta' | 'Transferencia'>('Efectivo')

  const [devolucionAbierta, setDevolucionAbierta] = useState(false)
  const [lineaDevolucion, setLineaDevolucion] = useState<number | null>(null)
  const [cantidadDevolucion, setCantidadDevolucion] = useState(1)
  const [motivoDevolucion, setMotivoDevolucion] = useState('')

  async function verDetalle(ventaId: number) {
    setCargandoDetalle(true)
    setAccionError(null)
    try {
      setDetalle(await ventasApi.obtener(ventaId))
    } finally {
      setCargandoDetalle(false)
    }
  }

  async function refrescarDetalle() {
    if (detalle) setDetalle(await ventasApi.obtener(detalle.ventaId))
    lista.reload()
  }

  async function anular() {
    if (!detalle) return
    setAccionError(null)
    try {
      await ventasApi.anular(detalle.ventaId)
      await refrescarDetalle()
    } catch (err) {
      setAccionError(err instanceof ApiError ? err.message : 'No se pudo anular la venta.')
    }
  }

  async function registrarPago() {
    if (!detalle) return
    setAccionError(null)
    try {
      await ventasApi.registrarPago(detalle.ventaId, monto, formaPago)
      setPagoAbierto(false)
      setMonto(0)
      await refrescarDetalle()
    } catch (err) {
      setAccionError(err instanceof ApiError ? err.message : 'No se pudo registrar el pago.')
    }
  }

  async function registrarDevolucion() {
    if (!detalle || lineaDevolucion === null) return
    setAccionError(null)
    try {
      await ventasApi.registrarDevolucion(detalle.ventaId, motivoDevolucion || null, [{ detalleVentaId: lineaDevolucion, cantidad: cantidadDevolucion }])
      setDevolucionAbierta(false)
      setLineaDevolucion(null)
      setMotivoDevolucion('')
      await refrescarDetalle()
    } catch (err) {
      setAccionError(err instanceof ApiError ? err.message : 'No se pudo registrar la devolucion.')
    }
  }

  const saldoPendienteCredito = detalle && detalle.tipoPago === 'Credito' ? detalle.total - detalle.pagos.reduce((s, p) => s + p.monto, 0) : 0

  return (
    <div>
      <PageHeader title="Ventas" subtitle="Historial de ventas registradas" />
      {lista.error && <ErrorBanner message={lista.error} />}

      {lista.loading ? (
        <Spinner />
      ) : !lista.data || lista.data.length === 0 ? (
        <EmptyState message="Aun no hay ventas registradas." />
      ) : (
        <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white">
          <table className="w-full">
            <thead className="border-b border-slate-200 bg-slate-50">
              <tr>
                <Th>Fecha</Th>
                <Th>Comprobante</Th>
                <Th>Cliente</Th>
                <Th>Pago</Th>
                <Th className="text-right">Total</Th>
                <Th>Estado</Th>
                <Th></Th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {lista.data.map((v) => (
                <tr key={v.ventaId} className="hover:bg-slate-50">
                  <Td>{formatDateTime(v.fechaVenta)}</Td>
                  <Td>{v.numeroComprobante ?? `#${v.ventaId}`}</Td>
                  <Td>{v.cliente ?? 'Consumidor final'}</Td>
                  <Td>
                    <Badge tone={v.tipoPago === 'Credito' ? 'blue' : 'slate'}>{v.tipoPago}</Badge>
                  </Td>
                  <Td className="text-right font-medium">{formatMoney(v.total)}</Td>
                  <Td>
                    <Badge tone={v.estado === 'Completada' ? 'green' : 'red'}>{v.estado}</Badge>
                  </Td>
                  <Td>
                    <Button variant="ghost" onClick={() => verDetalle(v.ventaId)}>
                      Ver
                    </Button>
                  </Td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {(detalle || cargandoDetalle) && (
        <Modal title={detalle ? `Venta ${detalle.numeroComprobante ?? `#${detalle.ventaId}`}` : 'Cargando...'} onClose={() => setDetalle(null)} wide>
          {cargandoDetalle || !detalle ? (
            <Spinner />
          ) : (
            <>
              {accionError && <ErrorBanner message={accionError} />}
              <div className="mb-4 flex items-center justify-between text-sm text-slate-500">
                <span>{formatDateTime(detalle.fechaVenta)}</span>
                <Badge tone={detalle.estado === 'Completada' ? 'green' : 'red'}>{detalle.estado}</Badge>
              </div>

              <table className="w-full">
                <thead>
                  <tr className="border-b border-slate-200 text-left text-xs font-semibold uppercase text-slate-500">
                    <th className="py-2">Producto</th>
                    <th className="py-2 text-right">Cantidad</th>
                    <th className="py-2 text-right">Precio</th>
                    <th className="py-2 text-right">Subtotal</th>
                    {detalle.estado === 'Completada' && <th></th>}
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100">
                  {detalle.detalle.map((d) => (
                    <tr key={d.detalleVentaId}>
                      <td className="py-2 text-sm font-medium text-slate-900">
                        {d.producto}
                        {d.cantidadDevuelta > 0 && <span className="ml-2 text-xs text-amber-600">({d.cantidadDevuelta} devuelta)</span>}
                      </td>
                      <td className="py-2 text-right text-sm">{d.cantidad}</td>
                      <td className="py-2 text-right text-sm">{formatMoney(d.precioUnitario)}</td>
                      <td className="py-2 text-right text-sm font-medium">{formatMoney(d.subtotal)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>

              <div className="mt-3 flex justify-end border-t border-slate-200 pt-3">
                <span className="text-lg font-bold text-slate-900">Total: {formatMoney(detalle.total)}</span>
              </div>

              {detalle.tipoPago === 'Credito' && (
                <div className="mt-4 rounded-lg bg-slate-50 p-3">
                  <p className="mb-2 text-sm font-medium text-slate-700">Pagos registrados</p>
                  {detalle.pagos.length === 0 ? (
                    <p className="text-sm text-slate-400">Sin abonos aun.</p>
                  ) : (
                    <ul className="space-y-1">
                      {detalle.pagos.map((p) => (
                        <li key={p.pagoVentaId} className="flex justify-between text-sm">
                          <span>
                            {formatDateTime(p.fechaPago)} · {p.formaPago}
                          </span>
                          <span className="font-medium">{formatMoney(p.monto)}</span>
                        </li>
                      ))}
                    </ul>
                  )}
                  <p className="mt-2 text-sm font-semibold text-red-600">Saldo pendiente: {formatMoney(saldoPendienteCredito)}</p>
                </div>
              )}

              {detalle.estado === 'Completada' && (
                <div className="mt-5 flex flex-wrap justify-end gap-2 border-t border-slate-200 pt-4">
                  {detalle.tipoPago === 'Credito' && saldoPendienteCredito > 0 && (
                    <Button variant="secondary" onClick={() => setPagoAbierto(true)}>
                      Registrar abono
                    </Button>
                  )}
                  <Button
                    variant="secondary"
                    onClick={() => {
                      setLineaDevolucion(null)
                      setCantidadDevolucion(1)
                      setMotivoDevolucion('')
                      setDevolucionAbierta(true)
                    }}
                  >
                    Registrar devolucion
                  </Button>
                  <Button variant="danger" onClick={anular}>
                    Anular venta
                  </Button>
                </div>
              )}
            </>
          )}
        </Modal>
      )}

      {pagoAbierto && detalle && (
        <Modal title="Registrar abono" onClose={() => setPagoAbierto(false)}>
          <Input label="Monto" type="number" step="0.01" value={monto} onChange={(e) => setMonto(Number(e.target.value))} className="mb-3" />
          <Select label="Forma de pago" value={formaPago} onChange={(e) => setFormaPago(e.target.value as typeof formaPago)}>
            <option value="Efectivo">Efectivo</option>
            <option value="Tarjeta">Tarjeta</option>
            <option value="Transferencia">Transferencia</option>
          </Select>
          <div className="mt-5 flex justify-end gap-2">
            <Button variant="secondary" onClick={() => setPagoAbierto(false)}>
              Cancelar
            </Button>
            <Button onClick={registrarPago} disabled={monto <= 0}>
              Confirmar
            </Button>
          </div>
        </Modal>
      )}

      {devolucionAbierta && detalle && (
        <Modal title="Registrar devolucion" onClose={() => setDevolucionAbierta(false)}>
          <Select
            label="Producto"
            value={lineaDevolucion ?? ''}
            onChange={(e) => setLineaDevolucion(e.target.value ? Number(e.target.value) : null)}
            className="mb-3"
          >
            <option value="">Selecciona...</option>
            {detalle.detalle
              .filter((d) => d.cantidad - d.cantidadDevuelta > 0)
              .map((d) => (
                <option key={d.detalleVentaId} value={d.detalleVentaId}>
                  {d.producto} (disponible: {d.cantidad - d.cantidadDevuelta})
                </option>
              ))}
          </Select>
          <Input
            label="Cantidad a devolver"
            type="number"
            min={1}
            value={cantidadDevolucion}
            onChange={(e) => setCantidadDevolucion(Number(e.target.value))}
            className="mb-3"
          />
          <Input label="Motivo (opcional)" value={motivoDevolucion} onChange={(e) => setMotivoDevolucion(e.target.value)} />
          <div className="mt-5 flex justify-end gap-2">
            <Button variant="secondary" onClick={() => setDevolucionAbierta(false)}>
              Cancelar
            </Button>
            <Button onClick={registrarDevolucion} disabled={lineaDevolucion === null || cantidadDevolucion <= 0}>
              Confirmar
            </Button>
          </div>
        </Modal>
      )}
    </div>
  )
}
