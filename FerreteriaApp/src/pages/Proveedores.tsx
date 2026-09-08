import { useState } from 'react'
import { ApiError } from '../api/client'
import { proveedores as proveedoresApi } from '../api/resources'
import type { Proveedor } from '../api/types'
import { Badge, Button, EmptyState, ErrorBanner, Input, Modal, PageHeader, Spinner, Td, Th } from '../components/ui'
import { useApi } from '../lib/useApi'

const emptyForm = { nombre: '', contacto: '', telefono: '', email: '', productosQueSuministra: '' }

export default function Proveedores() {
  const lista = useApi(() => proveedoresApi.listar(), [])

  const [modalAbierto, setModalAbierto] = useState(false)
  const [editando, setEditando] = useState<Proveedor | null>(null)
  const [form, setForm] = useState(emptyForm)
  const [guardando, setGuardando] = useState(false)
  const [errorForm, setErrorForm] = useState<string | null>(null)

  function abrirNuevo() {
    setEditando(null)
    setForm(emptyForm)
    setErrorForm(null)
    setModalAbierto(true)
  }

  function abrirEditar(p: Proveedor) {
    setEditando(p)
    setForm({
      nombre: p.nombre,
      contacto: p.contacto ?? '',
      telefono: p.telefono ?? '',
      email: p.email ?? '',
      productosQueSuministra: p.productosQueSuministra ?? '',
    })
    setErrorForm(null)
    setModalAbierto(true)
  }

  async function guardar() {
    setGuardando(true)
    setErrorForm(null)
    const dto = {
      nombre: form.nombre,
      contacto: form.contacto || null,
      telefono: form.telefono || null,
      email: form.email || null,
      productosQueSuministra: form.productosQueSuministra || null,
    }
    try {
      if (editando) {
        await proveedoresApi.actualizar(editando.proveedorId, { ...dto, activo: editando.activo })
      } else {
        await proveedoresApi.crear(dto)
      }
      setModalAbierto(false)
      lista.reload()
    } catch (err) {
      setErrorForm(err instanceof ApiError ? err.message : 'No se pudo guardar el proveedor.')
    } finally {
      setGuardando(false)
    }
  }

  async function desactivar(p: Proveedor) {
    await proveedoresApi.desactivar(p.proveedorId)
    lista.reload()
  }

  return (
    <div>
      <PageHeader title="Proveedores" action={<Button onClick={abrirNuevo}>+ Nuevo proveedor</Button>} />
      {lista.error && <ErrorBanner message={lista.error} />}

      {lista.loading ? (
        <Spinner />
      ) : !lista.data || lista.data.length === 0 ? (
        <EmptyState message="Aun no hay proveedores registrados." />
      ) : (
        <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white">
          <table className="w-full">
            <thead className="border-b border-slate-200 bg-slate-50">
              <tr>
                <Th>Nombre</Th>
                <Th>Contacto</Th>
                <Th>Telefono</Th>
                <Th>Suministra</Th>
                <Th>Estado</Th>
                <Th></Th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {lista.data.map((p) => (
                <tr key={p.proveedorId} className="hover:bg-slate-50">
                  <Td className="font-medium text-slate-900">{p.nombre}</Td>
                  <Td>{p.contacto ?? '—'}</Td>
                  <Td>{p.telefono ?? '—'}</Td>
                  <Td className="max-w-xs truncate">{p.productosQueSuministra ?? '—'}</Td>
                  <Td>{p.activo ? <Badge tone="green">Activo</Badge> : <Badge tone="slate">Inactivo</Badge>}</Td>
                  <Td>
                    <div className="flex justify-end gap-2">
                      <Button variant="ghost" onClick={() => abrirEditar(p)}>
                        Editar
                      </Button>
                      {p.activo && (
                        <Button variant="ghost" onClick={() => desactivar(p)}>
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
        <Modal title={editando ? 'Editar proveedor' : 'Nuevo proveedor'} onClose={() => setModalAbierto(false)}>
          {errorForm && <ErrorBanner message={errorForm} />}
          <div className="space-y-3">
            <Input label="Nombre" value={form.nombre} onChange={(e) => setForm({ ...form, nombre: e.target.value })} />
            <Input label="Contacto" value={form.contacto} onChange={(e) => setForm({ ...form, contacto: e.target.value })} />
            <Input label="Telefono" value={form.telefono} onChange={(e) => setForm({ ...form, telefono: e.target.value })} />
            <Input label="Email" value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} />
            <Input
              label="Productos que suministra"
              value={form.productosQueSuministra}
              onChange={(e) => setForm({ ...form, productosQueSuministra: e.target.value })}
            />
          </div>
          <div className="mt-5 flex justify-end gap-2">
            <Button variant="secondary" onClick={() => setModalAbierto(false)}>
              Cancelar
            </Button>
            <Button onClick={guardar} disabled={guardando || !form.nombre}>
              {guardando ? 'Guardando...' : 'Guardar'}
            </Button>
          </div>
        </Modal>
      )}
    </div>
  )
}
