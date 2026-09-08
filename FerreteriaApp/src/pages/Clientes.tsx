import { useState } from 'react'
import { ApiError } from '../api/client'
import { clientes as clientesApi } from '../api/resources'
import type { ClienteList, EstadoCuenta } from '../api/types'
import { Badge, Button, EmptyState, ErrorBanner, Input, Modal, PageHeader, Select, Spinner, Td, Th } from '../components/ui'
import { formatDate, formatMoney } from '../lib/format'
import { useApi } from '../lib/useApi'

const emptyForm = { nombre: '', documento: '', telefono: '', direccion: '', tipoCliente: 'Consumidor' as 'Consumidor' | 'Mayorista', limiteCredito: 0 }

export default function Clientes() {
  const lista = useApi(() => clientesApi.listar(), [])

  const [modalAbierto, setModalAbierto] = useState(false)
  const [editando, setEditando] = useState<ClienteList | null>(null)
  const [form, setForm] = useState(emptyForm)
  const [guardando, setGuardando] = useState(false)
  const [errorForm, setErrorForm] = useState<string | null>(null)

  const [estadoAbierto, setEstadoAbierto] = useState<EstadoCuenta | null>(null)
  const [cargandoEstado, setCargandoEstado] = useState(false)

  function abrirNuevo() {
    setEditando(null)
    setForm(emptyForm)
    setErrorForm(null)
    setModalAbierto(true)
  }

  function abrirEditar(c: ClienteList) {
    setEditando(c)
    setForm({
      nombre: c.nombre,
      documento: c.documento ?? '',
      telefono: c.telefono ?? '',
      direccion: '',
      tipoCliente: c.tipoCliente,
      limiteCredito: c.limiteCredito,
    })
    setErrorForm(null)
    setModalAbierto(true)
  }

  async function guardar() {
    setGuardando(true)
    setErrorForm(null)
    const dto = {
      nombre: form.nombre,
      documento: form.documento || null,
      telefono: form.telefono || null,
      direccion: form.direccion || null,
      tipoCliente: form.tipoCliente,
      limiteCredito: form.limiteCredito,
    }
    try {
      if (editando) {
        await clientesApi.actualizar(editando.clienteId, dto)
      } else {
        await clientesApi.crear(dto)
      }
      setModalAbierto(false)
      lista.reload()
    } catch (err) {
      setErrorForm(err instanceof ApiError ? err.message : 'No se pudo guardar el cliente.')
    } finally {
      setGuardando(false)
    }
  }

  async function verEstadoCuenta(c: ClienteList) {
    setCargandoEstado(true)
    try {
      setEstadoAbierto(await clientesApi.estadoCuenta(c.clienteId))
    } finally {
      setCargandoEstado(false)
    }
  }

  return (
    <div>
      <PageHeader title="Clientes" action={<Button onClick={abrirNuevo}>+ Nuevo cliente</Button>} />
      {lista.error && <ErrorBanner message={lista.error} />}

      {lista.loading ? (
        <Spinner />
      ) : !lista.data || lista.data.length === 0 ? (
        <EmptyState message="Aun no hay clientes registrados." />
      ) : (
        <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white">
          <table className="w-full">
            <thead className="border-b border-slate-200 bg-slate-50">
              <tr>
                <Th>Nombre</Th>
                <Th>Documento</Th>
                <Th>Tipo</Th>
                <Th className="text-right">Limite credito</Th>
                <Th className="text-right">Saldo pendiente</Th>
                <Th></Th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {lista.data.map((c) => (
                <tr key={c.clienteId} className="hover:bg-slate-50">
                  <Td className="font-medium text-slate-900">{c.nombre}</Td>
                  <Td>{c.documento ?? '—'}</Td>
                  <Td>
                    <Badge tone={c.tipoCliente === 'Mayorista' ? 'blue' : 'slate'}>{c.tipoCliente}</Badge>
                  </Td>
                  <Td className="text-right">{formatMoney(c.limiteCredito)}</Td>
                  <Td className={`text-right font-medium ${c.saldoPendiente > 0 ? 'text-red-600' : 'text-slate-500'}`}>
                    {formatMoney(c.saldoPendiente)}
                  </Td>
                  <Td>
                    <div className="flex justify-end gap-2">
                      <Button variant="ghost" onClick={() => verEstadoCuenta(c)}>
                        Estado de cuenta
                      </Button>
                      <Button variant="ghost" onClick={() => abrirEditar(c)}>
                        Editar
                      </Button>
                    </div>
                  </Td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {modalAbierto && (
        <Modal title={editando ? 'Editar cliente' : 'Nuevo cliente'} onClose={() => setModalAbierto(false)}>
          {errorForm && <ErrorBanner message={errorForm} />}
          <div className="space-y-3">
            <Input label="Nombre" value={form.nombre} onChange={(e) => setForm({ ...form, nombre: e.target.value })} />
            <Input label="Documento (DUI/NIT)" value={form.documento} onChange={(e) => setForm({ ...form, documento: e.target.value })} />
            <Input label="Telefono" value={form.telefono} onChange={(e) => setForm({ ...form, telefono: e.target.value })} />
            <Input label="Direccion" value={form.direccion} onChange={(e) => setForm({ ...form, direccion: e.target.value })} />
            <Select
              label="Tipo de cliente"
              value={form.tipoCliente}
              onChange={(e) => setForm({ ...form, tipoCliente: e.target.value as 'Consumidor' | 'Mayorista' })}
            >
              <option value="Consumidor">Consumidor</option>
              <option value="Mayorista">Mayorista</option>
            </Select>
            <Input
              label="Limite de credito"
              type="number"
              step="0.01"
              value={form.limiteCredito}
              onChange={(e) => setForm({ ...form, limiteCredito: Number(e.target.value) })}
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

      {estadoAbierto && (
        <Modal title={`Estado de cuenta: ${estadoAbierto.nombre}`} onClose={() => setEstadoAbierto(null)} wide>
          {cargandoEstado ? (
            <Spinner />
          ) : (
            <>
              <div className="mb-4 grid grid-cols-2 gap-4">
                <div className="rounded-lg bg-slate-50 p-3">
                  <p className="text-xs text-slate-500">Limite de credito</p>
                  <p className="text-lg font-semibold text-slate-900">{formatMoney(estadoAbierto.limiteCredito)}</p>
                </div>
                <div className="rounded-lg bg-red-50 p-3">
                  <p className="text-xs text-red-500">Saldo pendiente</p>
                  <p className="text-lg font-semibold text-red-700">{formatMoney(estadoAbierto.saldoPendiente)}</p>
                </div>
              </div>
              {estadoAbierto.ventasConSaldo.length === 0 ? (
                <EmptyState message="No tiene ventas al credito con saldo pendiente." />
              ) : (
                <table className="w-full">
                  <thead>
                    <tr className="border-b border-slate-200 text-left text-xs font-semibold uppercase text-slate-500">
                      <th className="py-2">Comprobante</th>
                      <th className="py-2">Fecha</th>
                      <th className="py-2 text-right">Total</th>
                      <th className="py-2 text-right">Saldo</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-slate-100">
                    {estadoAbierto.ventasConSaldo.map((v) => (
                      <tr key={v.ventaId}>
                        <td className="py-2 text-sm">{v.numeroComprobante ?? `Venta #${v.ventaId}`}</td>
                        <td className="py-2 text-sm text-slate-500">{formatDate(v.fechaVenta)}</td>
                        <td className="py-2 text-right text-sm">{formatMoney(v.total)}</td>
                        <td className="py-2 text-right text-sm font-medium text-red-600">{formatMoney(v.saldoVenta)}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </>
          )}
        </Modal>
      )}
    </div>
  )
}
