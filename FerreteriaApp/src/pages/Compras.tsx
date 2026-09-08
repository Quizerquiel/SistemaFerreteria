import { useState } from 'react'
import { ApiError } from '../api/client'
import { compras as comprasApi, productos as productosApi, proveedores as proveedoresApi } from '../api/resources'
import type { DetalleCompraItem } from '../api/types'
import { Badge, Button, EmptyState, ErrorBanner, Input, Modal, PageHeader, Select, Spinner, Td, Th } from '../components/ui'
import { formatDate, formatMoney } from '../lib/format'
import { useApi } from '../lib/useApi'

interface FilaDetalle extends DetalleCompraItem {
  key: number
}

export default function Compras() {
  const lista = useApi(() => comprasApi.listar(), [])
  const proveedores = useApi(() => proveedoresApi.listar(), [])
  const productos = useApi(() => productosApi.listar(), [])

  const [modalAbierto, setModalAbierto] = useState(false)
  const [proveedorId, setProveedorId] = useState(0)
  const [numeroFactura, setNumeroFactura] = useState('')
  const [filas, setFilas] = useState<FilaDetalle[]>([{ key: 1, productoId: 0, cantidad: 1, costoUnitario: 0 }])
  const [guardando, setGuardando] = useState(false)
  const [errorForm, setErrorForm] = useState<string | null>(null)

  function abrirNueva() {
    setProveedorId(0)
    setNumeroFactura('')
    setFilas([{ key: Date.now(), productoId: 0, cantidad: 1, costoUnitario: 0 }])
    setErrorForm(null)
    setModalAbierto(true)
  }

  function actualizarFila(key: number, cambios: Partial<FilaDetalle>) {
    setFilas((actual) => actual.map((f) => (f.key === key ? { ...f, ...cambios } : f)))
  }

  function agregarFila() {
    setFilas((actual) => [...actual, { key: Date.now(), productoId: 0, cantidad: 1, costoUnitario: 0 }])
  }

  function quitarFila(key: number) {
    setFilas((actual) => actual.filter((f) => f.key !== key))
  }

  function seleccionarProducto(key: number, productoId: number) {
    actualizarFila(key, { productoId })
  }

  const total = filas.reduce((sum, f) => sum + f.cantidad * f.costoUnitario, 0)

  async function guardar() {
    setGuardando(true)
    setErrorForm(null)
    try {
      const detalle = filas.filter((f) => f.productoId > 0 && f.cantidad > 0)
      await comprasApi.crear({ proveedorId, sucursalId: 1, numeroFactura: numeroFactura || null, detalle })
      setModalAbierto(false)
      lista.reload()
    } catch (err) {
      setErrorForm(err instanceof ApiError ? err.message : 'No se pudo registrar la compra.')
    } finally {
      setGuardando(false)
    }
  }

  const puedeGuardar = proveedorId > 0 && filas.some((f) => f.productoId > 0 && f.cantidad > 0 && f.costoUnitario >= 0)

  return (
    <div>
      <PageHeader title="Compras" subtitle="Historial de compras a proveedores" action={<Button onClick={abrirNueva}>+ Nueva compra</Button>} />
      {lista.error && <ErrorBanner message={lista.error} />}

      {lista.loading ? (
        <Spinner />
      ) : !lista.data || lista.data.length === 0 ? (
        <EmptyState message="Aun no hay compras registradas." />
      ) : (
        <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white">
          <table className="w-full">
            <thead className="border-b border-slate-200 bg-slate-50">
              <tr>
                <Th>Fecha</Th>
                <Th>Proveedor</Th>
                <Th>Factura</Th>
                <Th className="text-right">Total</Th>
                <Th>Estado</Th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {lista.data.map((c) => (
                <tr key={c.compraId} className="hover:bg-slate-50">
                  <Td>{formatDate(c.fechaCompra)}</Td>
                  <Td className="font-medium text-slate-900">{c.proveedor}</Td>
                  <Td>{c.numeroFactura ?? '—'}</Td>
                  <Td className="text-right font-medium">{formatMoney(c.total)}</Td>
                  <Td>
                    <Badge tone={c.estado === 'Completada' ? 'green' : 'slate'}>{c.estado}</Badge>
                  </Td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {modalAbierto && (
        <Modal title="Nueva compra" onClose={() => setModalAbierto(false)} wide>
          {errorForm && <ErrorBanner message={errorForm} />}
          <div className="grid grid-cols-2 gap-4">
            <Select label="Proveedor" value={proveedorId} onChange={(e) => setProveedorId(Number(e.target.value))}>
              <option value={0}>Selecciona...</option>
              {proveedores.data?.map((p) => (
                <option key={p.proveedorId} value={p.proveedorId}>
                  {p.nombre}
                </option>
              ))}
            </Select>
            <Input label="No. de factura (opcional)" value={numeroFactura} onChange={(e) => setNumeroFactura(e.target.value)} />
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
                    {productos.data?.map((p) => (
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
                    placeholder="Costo unit."
                    value={f.costoUnitario}
                    onChange={(e) => actualizarFila(f.key, { costoUnitario: Number(e.target.value) })}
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
            <Button onClick={guardar} disabled={guardando || !puedeGuardar}>
              {guardando ? 'Guardando...' : 'Registrar compra'}
            </Button>
          </div>
        </Modal>
      )}
    </div>
  )
}
