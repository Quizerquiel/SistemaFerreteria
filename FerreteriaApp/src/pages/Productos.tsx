import { useMemo, useState } from 'react'
import { catalogos, productos as productosApi } from '../api/resources'
import { ApiError } from '../api/client'
import type { ProductoCreate, ProductoList } from '../api/types'
import { Badge, Button, EmptyState, ErrorBanner, Input, Modal, PageHeader, Select, Spinner, Td, Th } from '../components/ui'
import { formatMoney } from '../lib/format'
import { useApi } from '../lib/useApi'

const emptyForm: ProductoCreate = {
  sku: '',
  codigoBarras: null,
  nombre: '',
  descripcion: null,
  categoriaId: 0,
  marcaId: null,
  unidadMedidaId: 0,
  precioCompra: 0,
  precioVenta: 0,
  precioMayoreo: null,
  cantidadMayoreo: null,
  stockMinimo: 0,
}

export default function Productos() {
  const lista = useApi(() => productosApi.listar(), [])
  const categorias = useApi(() => catalogos.categorias(), [])
  const marcas = useApi(() => catalogos.marcas(), [])
  const unidades = useApi(() => catalogos.unidadesMedida(), [])

  const [busqueda, setBusqueda] = useState('')
  const [modalAbierto, setModalAbierto] = useState(false)
  const [editando, setEditando] = useState<ProductoList | null>(null)
  const [form, setForm] = useState<ProductoCreate>(emptyForm)
  const [guardando, setGuardando] = useState(false)
  const [errorForm, setErrorForm] = useState<string | null>(null)

  const filtrados = useMemo(() => {
    if (!lista.data) return []
    const t = busqueda.trim().toLowerCase()
    if (!t) return lista.data
    return lista.data.filter((p) => p.nombre.toLowerCase().includes(t) || p.sku.toLowerCase().includes(t))
  }, [lista.data, busqueda])

  function abrirNuevo() {
    setEditando(null)
    setForm(emptyForm)
    setErrorForm(null)
    setModalAbierto(true)
  }

  async function abrirEditar(p: ProductoList) {
    setErrorForm(null)
    const detalle = await productosApi.obtener(p.productoId)
    setEditando(p)
    setForm({
      sku: detalle.sku,
      codigoBarras: detalle.codigoBarras,
      nombre: detalle.nombre,
      descripcion: detalle.descripcion,
      categoriaId: detalle.categoriaId,
      marcaId: detalle.marcaId,
      unidadMedidaId: detalle.unidadMedidaId,
      precioCompra: detalle.precioCompra,
      precioVenta: detalle.precioVenta,
      precioMayoreo: detalle.precioMayoreo,
      cantidadMayoreo: detalle.cantidadMayoreo,
      stockMinimo: detalle.stockMinimo,
    })
    setModalAbierto(true)
  }

  async function guardar() {
    setGuardando(true)
    setErrorForm(null)
    try {
      if (editando) {
        await productosApi.actualizar(editando.productoId, { ...form, activo: editando.activo })
      } else {
        await productosApi.crear(form)
      }
      setModalAbierto(false)
      lista.reload()
    } catch (err) {
      setErrorForm(err instanceof ApiError ? err.message : 'No se pudo guardar el producto.')
    } finally {
      setGuardando(false)
    }
  }

  async function toggleActivo(p: ProductoList) {
    if (p.activo) {
      await productosApi.desactivar(p.productoId)
      lista.reload()
    }
  }

  const cargando = lista.loading || categorias.loading || marcas.loading || unidades.loading

  return (
    <div>
      <PageHeader
        title="Productos"
        subtitle={`${lista.data?.length ?? 0} productos registrados`}
        action={<Button onClick={abrirNuevo}>+ Nuevo producto</Button>}
      />

      {lista.error && <ErrorBanner message={lista.error} />}

      <Input placeholder="Buscar por nombre o SKU..." value={busqueda} onChange={(e) => setBusqueda(e.target.value)} className="mb-4 max-w-sm" />

      {cargando ? (
        <Spinner />
      ) : filtrados.length === 0 ? (
        <EmptyState message="No se encontraron productos." />
      ) : (
        <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white">
          <table className="w-full">
            <thead className="border-b border-slate-200 bg-slate-50">
              <tr>
                <Th>SKU</Th>
                <Th>Nombre</Th>
                <Th>Categoria</Th>
                <Th>Marca</Th>
                <Th className="text-right">Precio</Th>
                <Th className="text-right">Stock</Th>
                <Th>Estado</Th>
                <Th></Th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {filtrados.map((p) => (
                <tr key={p.productoId} className="hover:bg-slate-50">
                  <Td className="font-mono text-xs">{p.sku}</Td>
                  <Td className="font-medium text-slate-900">{p.nombre}</Td>
                  <Td>{p.categoria}</Td>
                  <Td>{p.marca ?? '—'}</Td>
                  <Td className="text-right">{formatMoney(p.precioVenta)}</Td>
                  <Td className="text-right">
                    <span className={p.stockActual < p.stockMinimo ? 'font-semibold text-amber-600' : ''}>{p.stockActual}</span>
                    <span className="text-slate-400"> / {p.stockMinimo}</span>
                  </Td>
                  <Td>{p.activo ? <Badge tone="green">Activo</Badge> : <Badge tone="slate">Inactivo</Badge>}</Td>
                  <Td>
                    <div className="flex justify-end gap-2">
                      <Button variant="ghost" onClick={() => abrirEditar(p)}>
                        Editar
                      </Button>
                      {p.activo && (
                        <Button variant="ghost" onClick={() => toggleActivo(p)}>
                          Desactivar
                        </Button>
                      )}
                    </div>
                  </Td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {modalAbierto && (
        <Modal title={editando ? 'Editar producto' : 'Nuevo producto'} onClose={() => setModalAbierto(false)} wide>
          {errorForm && <ErrorBanner message={errorForm} />}
          <div className="grid grid-cols-2 gap-4">
            <Input label="SKU" value={form.sku} onChange={(e) => setForm({ ...form, sku: e.target.value })} />
            <Input
              label="Codigo de barras"
              value={form.codigoBarras ?? ''}
              onChange={(e) => setForm({ ...form, codigoBarras: e.target.value || null })}
            />
            <div className="col-span-2">
              <Input label="Nombre" value={form.nombre} onChange={(e) => setForm({ ...form, nombre: e.target.value })} />
            </div>
            <div className="col-span-2">
              <Input
                label="Descripcion"
                value={form.descripcion ?? ''}
                onChange={(e) => setForm({ ...form, descripcion: e.target.value || null })}
              />
            </div>
            <Select
              label="Categoria"
              value={form.categoriaId}
              onChange={(e) => setForm({ ...form, categoriaId: Number(e.target.value) })}
            >
              <option value={0}>Selecciona...</option>
              {categorias.data?.map((c) => (
                <option key={c.categoriaId} value={c.categoriaId}>
                  {c.nombre}
                </option>
              ))}
            </Select>
            <Select
              label="Marca"
              value={form.marcaId ?? ''}
              onChange={(e) => setForm({ ...form, marcaId: e.target.value ? Number(e.target.value) : null })}
            >
              <option value="">Sin marca</option>
              {marcas.data?.map((m) => (
                <option key={m.marcaId} value={m.marcaId}>
                  {m.nombre}
                </option>
              ))}
            </Select>
            <Select
              label="Unidad de medida"
              value={form.unidadMedidaId}
              onChange={(e) => setForm({ ...form, unidadMedidaId: Number(e.target.value) })}
            >
              <option value={0}>Selecciona...</option>
              {unidades.data?.map((u) => (
                <option key={u.unidadMedidaId} value={u.unidadMedidaId}>
                  {u.nombre}
                </option>
              ))}
            </Select>
            <Input
              label="Stock minimo"
              type="number"
              value={form.stockMinimo}
              onChange={(e) => setForm({ ...form, stockMinimo: Number(e.target.value) })}
            />
            <Input
              label="Precio de compra"
              type="number"
              step="0.01"
              value={form.precioCompra}
              onChange={(e) => setForm({ ...form, precioCompra: Number(e.target.value) })}
            />
            <Input
              label="Precio de venta"
              type="number"
              step="0.01"
              value={form.precioVenta}
              onChange={(e) => setForm({ ...form, precioVenta: Number(e.target.value) })}
            />
            <Input
              label="Precio mayoreo (opcional)"
              type="number"
              step="0.01"
              value={form.precioMayoreo ?? ''}
              onChange={(e) => setForm({ ...form, precioMayoreo: e.target.value ? Number(e.target.value) : null })}
            />
            <Input
              label="Cantidad minima para mayoreo"
              type="number"
              value={form.cantidadMayoreo ?? ''}
              onChange={(e) => setForm({ ...form, cantidadMayoreo: e.target.value ? Number(e.target.value) : null })}
            />
          </div>
          <div className="mt-5 flex justify-end gap-2">
            <Button variant="secondary" onClick={() => setModalAbierto(false)}>
              Cancelar
            </Button>
            <Button onClick={guardar} disabled={guardando || !form.nombre || !form.sku || !form.categoriaId || !form.unidadMedidaId}>
              {guardando ? 'Guardando...' : 'Guardar'}
            </Button>
          </div>
        </Modal>
      )}
    </div>
  )
}
