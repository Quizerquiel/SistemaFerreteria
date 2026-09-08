import { useEffect, useState } from 'react'
import { ApiError } from '../api/client'
import { caja as cajaApi } from '../api/resources'
import type { CierreCaja } from '../api/types'
import { Badge, Button, Card, EmptyState, ErrorBanner, Input, PageHeader, Spinner, Td, Th } from '../components/ui'
import { formatDateTime, formatMoney } from '../lib/format'
import { useApi } from '../lib/useApi'

const SUCURSAL_ID = 1

export default function Caja() {
  const historial = useApi(() => cajaApi.listar(), [])
  const [abierto, setAbierto] = useState<CierreCaja | null | undefined>(undefined)
  const [error, setError] = useState<string | null>(null)

  const [montoInicial, setMontoInicial] = useState(50)
  const [montoContado, setMontoContado] = useState(0)
  const [observaciones, setObservaciones] = useState('')
  const [procesando, setProcesando] = useState(false)

  async function cargarAbierto() {
    try {
      setAbierto(await cajaApi.abierto(SUCURSAL_ID))
    } catch (err) {
      if (err instanceof ApiError && err.status === 404) setAbierto(null)
      else setError('No se pudo consultar el turno actual.')
    }
  }

  useEffect(() => {
    cargarAbierto()
  }, [])

  async function abrirTurno() {
    setProcesando(true)
    setError(null)
    try {
      await cajaApi.abrir(SUCURSAL_ID, montoInicial)
      await cargarAbierto()
      historial.reload()
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'No se pudo abrir el turno.')
    } finally {
      setProcesando(false)
    }
  }

  async function cerrarTurno() {
    if (!abierto) return
    setProcesando(true)
    setError(null)
    try {
      await cajaApi.cerrar(abierto.cierreCajaId, montoContado, observaciones || null)
      setMontoContado(0)
      setObservaciones('')
      await cargarAbierto()
      historial.reload()
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'No se pudo cerrar el turno.')
    } finally {
      setProcesando(false)
    }
  }

  return (
    <div>
      <PageHeader title="Caja" subtitle="Apertura y cierre de turno" />
      {error && <ErrorBanner message={error} />}

      <Card className="mb-6 max-w-lg p-5">
        {abierto === undefined ? (
          <Spinner />
        ) : abierto === null ? (
          <>
            <p className="mb-3 text-sm text-slate-600">No hay ningun turno abierto en esta sucursal.</p>
            <Input label="Monto inicial" type="number" step="0.01" value={montoInicial} onChange={(e) => setMontoInicial(Number(e.target.value))} className="mb-3" />
            <Button onClick={abrirTurno} disabled={procesando}>
              {procesando ? 'Abriendo...' : 'Abrir turno'}
            </Button>
          </>
        ) : (
          <>
            <div className="mb-3 flex items-center justify-between">
              <div>
                <p className="text-sm text-slate-500">Turno abierto desde</p>
                <p className="font-medium text-slate-900">{formatDateTime(abierto.fechaApertura)}</p>
              </div>
              <Badge tone="green">Abierto</Badge>
            </div>
            <p className="mb-3 text-sm text-slate-600">Monto inicial: {formatMoney(abierto.montoInicial)}</p>
            <Input
              label="Monto final contado (efectivo en caja)"
              type="number"
              step="0.01"
              value={montoContado}
              onChange={(e) => setMontoContado(Number(e.target.value))}
              className="mb-3"
            />
            <Input label="Observaciones (opcional)" value={observaciones} onChange={(e) => setObservaciones(e.target.value)} className="mb-3" />
            <Button variant="danger" onClick={cerrarTurno} disabled={procesando}>
              {procesando ? 'Cerrando...' : 'Cerrar turno'}
            </Button>
          </>
        )}
      </Card>

      <h2 className="mb-3 font-semibold text-slate-900">Historial de turnos</h2>
      {historial.loading ? (
        <Spinner />
      ) : !historial.data || historial.data.length === 0 ? (
        <EmptyState message="Aun no hay turnos registrados." />
      ) : (
        <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white">
          <table className="w-full">
            <thead className="border-b border-slate-200 bg-slate-50">
              <tr>
                <Th>Apertura</Th>
                <Th>Cierre</Th>
                <Th className="text-right">Inicial</Th>
                <Th className="text-right">Sistema</Th>
                <Th className="text-right">Contado</Th>
                <Th className="text-right">Diferencia</Th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {historial.data.map((c) => (
                <tr key={c.cierreCajaId} className="hover:bg-slate-50">
                  <Td>{formatDateTime(c.fechaApertura)}</Td>
                  <Td>{c.fechaCierre ? formatDateTime(c.fechaCierre) : <Badge tone="amber">Abierto</Badge>}</Td>
                  <Td className="text-right">{formatMoney(c.montoInicial)}</Td>
                  <Td className="text-right">{c.montoFinalSistema != null ? formatMoney(c.montoFinalSistema) : '—'}</Td>
                  <Td className="text-right">{c.montoFinalContado != null ? formatMoney(c.montoFinalContado) : '—'}</Td>
                  <Td className={`text-right font-medium ${c.diferencia != null && c.diferencia !== 0 ? 'text-amber-600' : ''}`}>
                    {c.diferencia != null ? formatMoney(c.diferencia) : '—'}
                  </Td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}
