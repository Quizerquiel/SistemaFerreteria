import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { ApiError } from '../api/client'
import { clientes as clientesApi, productos as productosApi, ventas as ventasApi } from '../api/resources'
import type { ClienteList, ProductoBusqueda, TipoPago } from '../api/types'
import { Button, Card, ErrorBanner, Input, Select } from '../components/ui'
import { formatMoney } from '../lib/format'
import { useApi } from '../lib/useApi'

const SUCURSAL_ID = 1

interface ItemCarrito {
  productoId: number
  nombre: string
  cantidad: number
  precioUnitario: number
  stockDisponible: number
}

function precioAplicable(p: ProductoBusqueda, cantidad: number): number {
  if (p.precioMayoreo != null && p.cantidadMayoreo != null && cantidad >= p.cantidadMayoreo) {
    return p.precioMayoreo
  }
  return p.precioVenta
}

export default function PuntoDeVenta() {
  const navigate = useNavigate()
  const clientesQuery = useApi(() => clientesApi.listar(), [])

  const [texto, setTexto] = useState('')
  const [resultados, setResultados] = useState<ProductoBusqueda[]>([])
  const [buscando, setBuscando] = useState(false)
  const [carrito, setCarrito] = useState<ItemCarrito[]>([])
  const [clienteId, setClienteId] = useState<number | null>(null)
  const [tipoPago, setTipoPago] = useState<TipoPago>('Contado')
  const [numeroComprobante, setNumeroComprobante] = useState('')
  const [procesando, setProcesando] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [ventaConfirmada, setVentaConfirmada] = useState<number | null>(null)

  async function buscar(t: string) {
    setTexto(t)
    if (t.trim().length < 2) {
      setResultados([])
      return
    }
    setBuscando(true)
    try {
      const data = await productosApi.buscar(t, SUCURSAL_ID)
      setResultados(data)
    } finally {
      setBuscando(false)
    }
  }

  function agregarAlCarrito(p: ProductoBusqueda) {
    setCarrito((actual) => {
      const existente = actual.find((i) => i.productoId === p.productoId)
      if (existente) {
        const nuevaCantidad = existente.cantidad + 1
        return actual.map((i) =>
          i.productoId === p.productoId ? { ...i, cantidad: nuevaCantidad, precioUnitario: precioAplicable(p, nuevaCantidad) } : i,
        )
      }
      return [...actual, { productoId: p.productoId, nombre: p.nombre, cantidad: 1, precioUnitario: precioAplicable(p, 1), stockDisponible: p.stockActual }]
    })
    setTexto('')
    setResultados([])
  }

  function cambiarCantidad(productoId: number, cantidad: number) {
    if (cantidad <= 0) {
      setCarrito((actual) => actual.filter((i) => i.productoId !== productoId))
      return
    }
    setCarrito((actual) => actual.map((i) => (i.productoId === productoId ? { ...i, cantidad } : i)))
  }

  function quitar(productoId: number) {
    setCarrito((actual) => actual.filter((i) => i.productoId !== productoId))
  }

  const total = carrito.reduce((sum, i) => sum + i.cantidad * i.precioUnitario, 0)

  async function confirmarVenta() {
    setProcesando(true)
    setError(null)
    try {
      const venta = await ventasApi.crear({
        sucursalId: SUCURSAL_ID,
        clienteId,
        cotizacionId: null,
        tipoPago,
        numeroComprobante: numeroComprobante || null,
        descuento: 0,
        detalle: carrito.map((i) => ({ productoId: i.productoId, cantidad: i.cantidad, precioUnitario: i.precioUnitario })),
      })
      setVentaConfirmada(venta.ventaId)
      setCarrito([])
      setNumeroComprobante('')
      setClienteId(null)
      setTipoPago('Contado')
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'No se pudo registrar la venta.')
    } finally {
      setProcesando(false)
    }
  }

  return (
    <div>
      <h1 className="mb-6 text-2xl font-semibold text-slate-900">Punto de venta</h1>

      {ventaConfirmada && (
        <div className="mb-4 flex items-center justify-between rounded-lg border border-emerald-200 bg-emerald-50 px-4 py-2.5 text-sm text-emerald-700">
          <span>Venta #{ventaConfirmada} registrada correctamente.</span>
          <button className="font-medium underline" onClick={() => navigate(`/ventas`)}>
            Ver ventas
          </button>
        </div>
      )}
      {error && <ErrorBanner message={error} />}

      <div className="grid grid-cols-1 gap-6 lg:grid-cols-3">
        <div className="lg:col-span-2">
          <Card className="p-5">
            <div className="relative">
              <Input
                placeholder="Buscar por nombre, SKU o codigo de barras..."
                value={texto}
                onChange={(e) => buscar(e.target.value)}
              />
              {texto.trim().length >= 2 && (
                <div className="absolute z-10 mt-1 w-full rounded-lg border border-slate-200 bg-white shadow-lg">
                  {buscando ? (
                    <p className="p-3 text-sm text-slate-400">Buscando...</p>
                  ) : resultados.length === 0 ? (
                    <p className="p-3 text-sm text-slate-400">Sin resultados.</p>
                  ) : (
                    resultados.map((p) => (
                      <button
                        key={p.productoId}
                        onClick={() => agregarAlCarrito(p)}
                        className="flex w-full items-center justify-between px-3 py-2 text-left text-sm hover:bg-slate-50"
                      >
                        <div>
                          <p className="font-medium text-slate-900">{p.nombre}</p>
                          <p className="text-xs text-slate-400">
                            {p.sku} · Stock: {p.stockActual}
                          </p>
                        </div>
                        <span className="font-medium text-slate-700">{formatMoney(p.precioVenta)}</span>
                      </button>
                    ))
                  )}
                </div>
              )}
            </div>

            <div className="mt-5">
              {carrito.length === 0 ? (
                <p className="py-8 text-center text-sm text-slate-400">El carrito esta vacio. Busca un producto para agregarlo.</p>
              ) : (
                <table className="w-full">
                  <thead>
                    <tr className="border-b border-slate-200 text-left text-xs font-semibold uppercase text-slate-500">
                      <th className="py-2">Producto</th>
                      <th className="py-2 text-center">Cantidad</th>
                      <th className="py-2 text-right">Precio</th>
                      <th className="py-2 text-right">Subtotal</th>
                      <th></th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-slate-100">
                    {carrito.map((i) => (
                      <tr key={i.productoId}>
                        <td className="py-2 text-sm font-medium text-slate-900">{i.nombre}</td>
                        <td className="py-2 text-center">
                          <input
                            type="number"
                            min={1}
                            max={i.stockDisponible}
                            value={i.cantidad}
                            onChange={(e) => cambiarCantidad(i.productoId, Number(e.target.value))}
                            className="w-16 rounded border border-slate-300 px-2 py-1 text-center text-sm"
                          />
                        </td>
                        <td className="py-2 text-right text-sm">{formatMoney(i.precioUnitario)}</td>
                        <td className="py-2 text-right text-sm font-medium">{formatMoney(i.cantidad * i.precioUnitario)}</td>
                        <td className="py-2 text-right">
                          <button onClick={() => quitar(i.productoId)} className="text-xs text-red-500 hover:underline">
                            Quitar
                          </button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </div>
          </Card>
        </div>

        <div>
          <Card className="sticky top-0 p-5">
            <h2 className="mb-4 font-semibold text-slate-900">Resumen</h2>

            <Select
              label="Cliente"
              value={clienteId ?? ''}
              onChange={(e) => setClienteId(e.target.value ? Number(e.target.value) : null)}
              className="mb-3"
            >
              <option value="">Consumidor final</option>
              {clientesQuery.data?.map((c: ClienteList) => (
                <option key={c.clienteId} value={c.clienteId}>
                  {c.nombre} {c.tipoCliente === 'Mayorista' ? '(Mayorista)' : ''}
                </option>
              ))}
            </Select>

            <Select label="Tipo de pago" value={tipoPago} onChange={(e) => setTipoPago(e.target.value as TipoPago)} className="mb-3">
              <option value="Contado">Contado</option>
              <option value="Credito" disabled={!clienteId}>
                Credito {!clienteId ? '(requiere cliente)' : ''}
              </option>
            </Select>

            <Input
              label="No. de comprobante (opcional)"
              value={numeroComprobante}
              onChange={(e) => setNumeroComprobante(e.target.value)}
              className="mb-4"
            />

            <div className="mb-4 flex items-center justify-between border-t border-slate-200 pt-4">
              <span className="text-sm font-medium text-slate-600">Total</span>
              <span className="text-2xl font-bold text-slate-900">{formatMoney(total)}</span>
            </div>

            <Button className="w-full justify-center" onClick={confirmarVenta} disabled={carrito.length === 0 || procesando}>
              {procesando ? 'Procesando...' : 'Confirmar venta'}
            </Button>
          </Card>
        </div>
      </div>
    </div>
  )
}
